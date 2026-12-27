using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ParticlePlayground
{
	[ExecuteInEditMode]
	public class PlaygroundTrails : MonoBehaviour
	{
		[HideInInspector]
		public PlaygroundParticlesC playgroundSystem;

		[HideInInspector]
		public Material material;

		[HideInInspector]
		public Gradient lifetimeColor = new Gradient();

		[HideInInspector]
		public AnimationCurve pointArrayAlpha;

		[HideInInspector]
		public TrailColorMode colorMode;

		[HideInInspector]
		public TrailUvMode uvMode;

		[HideInInspector]
		public TrailRenderMode renderMode;

		[HideInInspector]
		public Transform billboardTransform;

		[HideInInspector]
		public Vector3 customRenderScale = Vector3.one;

		[HideInInspector]
		public bool receiveShadows;

		[HideInInspector]
		public ShadowCastingMode shadowCastingMode;

		[HideInInspector]
		public float time = 3f;

		public AnimationCurve timeWidth;

		public float widthScale = 0.1f;

		public float minVertexDistance = 0.1f;

		public float maxVertexDistance = 100f;

		public float maxPathDeviation = 1f;

		public bool createPointsOnCollision;

		public int maxPoints = 100;

		public bool createFirstPointOnParticleBirth;

		public bool createLastPointOnParticleDeath;

		public bool multithreading = true;

		[HideInInspector]
		public PlaygroundEventC birthEvent;

		[HideInInspector]
		public PlaygroundEventC deathEvent;

		[HideInInspector]
		public PlaygroundEventC collisionEvent;

		private List<ParticlePlaygroundTrail> _trails = new List<ParticlePlaygroundTrail>();

		private Transform _parentTransform;

		private GameObject _parentGameObject;

		private Material _materialCache;

		private float _calculationStartTime;

		private int _currentParticleCount;

		private float _currentParticleMinLifetime;

		private float _currentParticleMaxLifetime;

		private bool _localSpace;

		private Vector3 _billboardTransformPosition;

		private object _locker = new object();

		private bool _isDoneThread = true;

		private Matrix4x4 _localMatrix;

		private readonly Queue<TrailParticleInfo> _birthQueue = new Queue<TrailParticleInfo>();

		private void OnEnable()
		{
			if (playgroundSystem == null)
			{
				playgroundSystem = GetComponent<PlaygroundParticlesC>();
			}
			if (billboardTransform == null)
			{
				billboardTransform = Camera.main.transform;
			}
			if (material == null)
			{
				material = new Material(Shader.Find("Playground/Vertex Color"));
				_materialCache = material;
			}
			ResetTrails();
			AddRequiredParticleEvents();
			if (timeWidth == null)
			{
				timeWidth = new AnimationCurve(DefaultWidthKeys());
			}
			if (pointArrayAlpha == null)
			{
				pointArrayAlpha = new AnimationCurve(DefaultWidthKeys());
			}
			_isDoneThread = true;
		}

		private void OnDisable()
		{
			DestroyAllTrails();
			RemoveRequiredEvents();
		}

		private void OnDestroy()
		{
			DestroyAllTrails();
			RemoveRequiredEvents();
		}

		private void Update()
		{
			maxPoints = Mathf.Clamp(maxPoints, 2, 32767);
			if (billboardTransform != null)
			{
				_billboardTransformPosition = billboardTransform.position;
			}
			if (playgroundSystem == null || !playgroundSystem.IsReady() || playgroundSystem.IsSettingParticleCount() || playgroundSystem.IsSettingLifetime() || playgroundSystem.particleCache == null || playgroundSystem.particleCache.Length == 0)
			{
				return;
			}
			if (_currentParticleCount != playgroundSystem.particleCount || _currentParticleMinLifetime != playgroundSystem.lifetimeMin || _currentParticleMaxLifetime != playgroundSystem.lifetime || _localSpace != (playgroundSystem.shurikenParticleSystem.simulationSpace == ParticleSystemSimulationSpace.Local))
			{
				ResetTrails();
			}
			if (_localSpace)
			{
				_localMatrix.SetTRS(playgroundSystem.particleSystemTransform.position, playgroundSystem.particleSystemTransform.rotation, playgroundSystem.particleSystemTransform.lossyScale);
			}
			if (material != _materialCache)
			{
				SetMaterial(material);
			}
			if (_isDoneThread)
			{
				for (int i = 0; i < _trails.Count; i++)
				{
					if (_trails[i].trailPoints != null && _trails[i].trailPoints.Count > 1 && _trails[i].trailPoints[_trails[i].trailPoints.Count - 1] != null && _trails[i].CanRemoveTrail())
					{
						RemoveTrail(i);
						i--;
						if (i < 0)
						{
							i = 0;
						}
					}
				}
			}
			while (_birthQueue.Count > 0)
			{
				AddTrail(_birthQueue.Dequeue());
			}
			for (int j = 0; j < _trails.Count; j++)
			{
				ParticlePlaygroundTrail particlePlaygroundTrail = _trails[j];
				particlePlaygroundTrail.trailRenderer.receiveShadows = receiveShadows;
				particlePlaygroundTrail.trailRenderer.shadowCastingMode = shadowCastingMode;
				if (_isDoneThread)
				{
					particlePlaygroundTrail.UpdateMesh();
				}
			}
			if (multithreading)
			{
				if (!_isDoneThread)
				{
					return;
				}
				_calculationStartTime = ((!Application.isPlaying) ? Time.realtimeSinceStartup : Time.time);
				_isDoneThread = false;
				PlaygroundC.RunAsync(() =>
				{
					lock (_locker)
					{
						if (!_isDoneThread)
						{
							CalculateTrail();
							_isDoneThread = true;
						}
					}
				});
			}
			else
			{
				_calculationStartTime = ((!Application.isPlaying) ? Time.realtimeSinceStartup : Time.time);
				CalculateTrail();
			}
		}

		private void OnParticleBirthEvent(PlaygroundEventParticle particle)
		{
			_birthQueue.Enqueue(new TrailParticleInfo(particle.particleId, particle.position, particle.velocity));
		}

		private void OnParticleDeathEvent(PlaygroundEventParticle particle)
		{
			int oldestTrailWithParticleId = GetOldestTrailWithParticleId(particle.particleId);
			if (oldestTrailWithParticleId > -1)
			{
				if (createLastPointOnParticleDeath)
				{
					_trails[oldestTrailWithParticleId].SetLastPoint(particle.position, particle.velocity, EvaluateWidth(0f), time, _calculationStartTime);
					return;
				}
				_trails[oldestTrailWithParticleId].SetParticlePosition(particle.position);
				_trails[oldestTrailWithParticleId].Die();
			}
		}

		private void OnParticleCollisionEvent(PlaygroundEventParticle particle)
		{
			if (createPointsOnCollision)
			{
				int newestTrailWithParticleId = GetNewestTrailWithParticleId(particle.particleId);
				if (newestTrailWithParticleId >= 0)
				{
					ParticlePlaygroundTrail particlePlaygroundTrail = _trails[newestTrailWithParticleId];
					particlePlaygroundTrail.AddPoint(playgroundSystem.particleCache[particle.particleId].position, EvaluateWidth(0f), time, _calculationStartTime);
				}
			}
		}

		public PlaygroundEventC GetBirthEvent()
		{
			return birthEvent;
		}

		public PlaygroundEventC GetDeathEvent()
		{
			return deathEvent;
		}

		public PlaygroundEventC GetCollisionEvent()
		{
			return collisionEvent;
		}

		public void AddRequiredParticleEvents()
		{
			if (playgroundSystem != null)
			{
				birthEvent = GetEventFromType(EVENTTYPEC.Birth);
				if (birthEvent == null)
				{
					birthEvent = PlaygroundC.CreateEvent(playgroundSystem);
					birthEvent.broadcastType = EVENTBROADCASTC.EventListeners;
					birthEvent.eventType = EVENTTYPEC.Birth;
				}
				birthEvent.particleEvent += OnParticleBirthEvent;
				deathEvent = GetEventFromType(EVENTTYPEC.Death);
				if (deathEvent == null)
				{
					deathEvent = PlaygroundC.CreateEvent(playgroundSystem);
					deathEvent.broadcastType = EVENTBROADCASTC.EventListeners;
					deathEvent.eventType = EVENTTYPEC.Death;
				}
				deathEvent.particleEvent += OnParticleDeathEvent;
				collisionEvent = GetEventFromType(EVENTTYPEC.Collision);
				if (collisionEvent == null)
				{
					collisionEvent = PlaygroundC.CreateEvent(playgroundSystem);
					collisionEvent.broadcastType = EVENTBROADCASTC.EventListeners;
					collisionEvent.eventType = EVENTTYPEC.Collision;
				}
				collisionEvent.particleEvent += OnParticleCollisionEvent;
			}
		}

		public void RemoveRequiredEvents()
		{
			if (playgroundSystem != null)
			{
				if (birthEvent != null)
				{
					birthEvent.particleEvent -= OnParticleBirthEvent;
					birthEvent = null;
				}
				if (deathEvent != null)
				{
					deathEvent.particleEvent -= OnParticleDeathEvent;
					deathEvent = null;
				}
				if (collisionEvent != null)
				{
					collisionEvent.particleEvent -= OnParticleCollisionEvent;
					collisionEvent = null;
				}
			}
		}

		public PlaygroundEventC GetEventFromType(EVENTTYPEC eventType)
		{
			for (int i = 0; i < playgroundSystem.events.Count; i++)
			{
				if (playgroundSystem.events[i].eventType == eventType)
				{
					return playgroundSystem.events[i];
				}
			}
			return null;
		}

		public Keyframe[] DefaultWidthKeys()
		{
			Keyframe[] array = new Keyframe[2];
			array[0].time = 0f;
			array[1].time = 1f;
			array[0].value = 1f;
			array[1].value = 1f;
			return array;
		}

		public void SetMaterial(Material material)
		{
			for (int i = 0; i < _trails.Count; i++)
			{
				if (_trails[i] != null && _trails[i].trailRenderer != null)
				{
					_trails[i].trailRenderer.sharedMaterial = material;
				}
			}
			_materialCache = material;
		}

		public float EvaluateWidth(float normalizedTime)
		{
			return timeWidth.Evaluate(normalizedTime) * widthScale;
		}

		public Color32 EvaluateColor(float normalizedTime)
		{
			return lifetimeColor.Evaluate(normalizedTime);
		}

		public Color32 EvaluateColor(int trailIndex, int trailPointIndex)
		{
			return lifetimeColor.Evaluate((float)trailPointIndex * 1f / (float)(_trails[trailIndex].GetBirthIterator() - 1));
		}

		public void AddTrail(TrailParticleInfo particleInfo)
		{
			if (_parentGameObject == null)
			{
				_parentGameObject = new GameObject("Playground Trails (" + playgroundSystem.name + ")", typeof(PlaygroundTrailParent));
				_parentTransform = _parentGameObject.transform;
				_parentGameObject.GetComponent<PlaygroundTrailParent>().trailsReference = this;
			}
			ParticlePlaygroundTrail particlePlaygroundTrail = new ParticlePlaygroundTrail(maxPoints);
			particlePlaygroundTrail.trailGameObject = new GameObject("Playground Trail " + particleInfo.particleId);
			particlePlaygroundTrail.trailTransform = particlePlaygroundTrail.trailGameObject.transform;
			particlePlaygroundTrail.trailTransform.parent = _parentTransform;
			particlePlaygroundTrail.trailRenderer = particlePlaygroundTrail.trailGameObject.AddComponent<MeshRenderer>();
			particlePlaygroundTrail.trailMeshFilter = particlePlaygroundTrail.trailGameObject.AddComponent<MeshFilter>();
			particlePlaygroundTrail.trailMesh = new Mesh();
			particlePlaygroundTrail.trailMesh.MarkDynamic();
			particlePlaygroundTrail.trailMeshFilter.sharedMesh = particlePlaygroundTrail.trailMesh;
			particlePlaygroundTrail.trailRenderer.sharedMaterial = material;
			particlePlaygroundTrail.particleId = particleInfo.particleId;
			if (createFirstPointOnParticleBirth)
			{
				particlePlaygroundTrail.SetFirstPoint(particleInfo.position, particleInfo.velocity, EvaluateWidth(0f), time, _calculationStartTime);
			}
			_trails.Add(particlePlaygroundTrail);
		}

		public int GetOldestTrailWithParticleId(int particleId)
		{
			for (int i = 0; i < _trails.Count; i++)
			{
				if (_trails[i].particleId == particleId && !_trails[i].IsDead())
				{
					return i;
				}
			}
			return -1;
		}

		public int GetNewestTrailWithParticleId(int particleId)
		{
			for (int num = _trails.Count - 1; num >= 0; num--)
			{
				if (_trails[num].particleId == particleId && !_trails[num].IsDead())
				{
					return num;
				}
			}
			return -1;
		}

		public Transform GetParentTransform()
		{
			return _parentTransform;
		}

		public GameObject GetParentGameObject()
		{
			return _parentGameObject;
		}

		public void StopTrail(int trailNumber)
		{
			if (trailNumber >= 0)
			{
				_trails[trailNumber].Die();
			}
		}

		public void StopOldestTrailWithParticleId(int particleId)
		{
			StopTrail(GetOldestTrailWithParticleId(particleId));
		}

		public void StopNewestTrailWithParticleId(int particleId)
		{
			StopTrail(GetNewestTrailWithParticleId(particleId));
		}

		public void ResetTrails()
		{
			DestroyAllTrails();
			if (playgroundSystem != null && base.gameObject.activeInHierarchy)
			{
				_currentParticleCount = playgroundSystem.particleCount;
				_currentParticleMinLifetime = playgroundSystem.lifetimeMin;
				_currentParticleMaxLifetime = playgroundSystem.lifetime;
				_localSpace = playgroundSystem.shurikenParticleSystem.simulationSpace == ParticleSystemSimulationSpace.Local;
			}
			_isDoneThread = true;
		}

		public void RemoveTrail(int index)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(_trails[index].trailGameObject);
			}
			else
			{
				Object.DestroyImmediate(_trails[index].trailGameObject);
			}
			_trails.RemoveAt(index);
		}

		public void DestroyAllTrails()
		{
			foreach (ParticlePlaygroundTrail trail in _trails)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(trail.trailGameObject);
				}
				else
				{
					Object.DestroyImmediate(trail.trailGameObject);
				}
			}
			if (_parentGameObject != null)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(_parentGameObject);
				}
				else
				{
					Object.DestroyImmediate(_parentGameObject);
				}
			}
			_trails.Clear();
			_birthQueue.Clear();
		}

		private void CalculateTrail()
		{
			for (int i = 0; i < _trails.Count; i++)
			{
				ParticlePlaygroundTrail particlePlaygroundTrail = _trails[i];
				if (particlePlaygroundTrail.CanRemoveTrail())
				{
					continue;
				}
				if (particlePlaygroundTrail.particleId >= 0 && !particlePlaygroundTrail.IsDead())
				{
					if (particlePlaygroundTrail.GetBirthIterator() > 0)
					{
						float num = Vector3.Distance(particlePlaygroundTrail.GetParticlePosition(), particlePlaygroundTrail.GetLastAddedPointPosition());
						if (num > minVertexDistance)
						{
							float pathDeviation = particlePlaygroundTrail.GetPathDeviation();
							if (num > maxVertexDistance || pathDeviation > maxPathDeviation)
							{
								particlePlaygroundTrail.AddPoint(playgroundSystem.particleCache[particlePlaygroundTrail.particleId].position, EvaluateWidth(0f), time, _calculationStartTime);
							}
						}
					}
					else
					{
						particlePlaygroundTrail.SetFirstPoint(playgroundSystem.particleCache[particlePlaygroundTrail.particleId].position, playgroundSystem.particleCache[particlePlaygroundTrail.particleId].velocity, EvaluateWidth(0f), time, _calculationStartTime);
					}
					particlePlaygroundTrail.SetParticlePosition(playgroundSystem.particleCache[particlePlaygroundTrail.particleId].position);
				}
				for (int j = 0; j < particlePlaygroundTrail.trailPoints.Count; j++)
				{
					TrailPoint trailPoint = particlePlaygroundTrail.trailPoints[j];
					if (trailPoint.CanRemove())
					{
						particlePlaygroundTrail.RemovePoint(j);
						if (!_localSpace)
						{
							continue;
						}
					}
					float normalizedLifetime = trailPoint.GetNormalizedLifetime();
					trailPoint.Update(_calculationStartTime, EvaluateWidth(normalizedLifetime));
					if (!particlePlaygroundTrail.IsDead() && j == particlePlaygroundTrail.trailPoints.Count - 1)
					{
						trailPoint.position = particlePlaygroundTrail.GetParticlePosition();
					}
					Vector3 vector = trailPoint.position;
					Vector3 vector2 = ((j >= particlePlaygroundTrail.trailPoints.Count - 1) ? (vector + (vector - particlePlaygroundTrail.trailPoints[j - 1].position)) : particlePlaygroundTrail.trailPoints[j + 1].position);
					Vector3 lhs = Vector3.up;
					switch (renderMode)
					{
					case TrailRenderMode.Vertical:
						lhs = Vector3.forward;
						break;
					case TrailRenderMode.Billboard:
						lhs = (_billboardTransformPosition - vector).normalized;
						break;
					}
					if (_localSpace)
					{
						vector = _localMatrix.MultiplyPoint3x4(vector);
						vector2 = _localMatrix.MultiplyPoint3x4(vector2);
					}
					Vector3 vector3 = ((renderMode == TrailRenderMode.CustomRenderScale) ? customRenderScale : Vector3.Cross(lhs, vector2 - vector).normalized);
					Vector3 vector4 = vector + vector3 * (trailPoint.width * 0.5f);
					Vector3 vector5 = vector - vector3 * (trailPoint.width * 0.5f);
					particlePlaygroundTrail.meshVerticesCache[j * 2] = vector4;
					particlePlaygroundTrail.meshVerticesCache[j * 2 + 1] = vector5;
					float x = ((uvMode != TrailUvMode.Lifetime) ? ((float)j * 1f / (float)(particlePlaygroundTrail.GetBirthIterator() - 1)) : normalizedLifetime);
					particlePlaygroundTrail.meshUvsCache[j * 2] = new Vector2(x, 0f);
					particlePlaygroundTrail.meshUvsCache[j * 2 + 1] = new Vector2(x, 1f);
					if (colorMode == TrailColorMode.Lifetime)
					{
						Color32 color = EvaluateColor(normalizedLifetime);
						color.a = (byte)((float)(int)color.a * pointArrayAlpha.Evaluate((float)j * 1f / (float)(particlePlaygroundTrail.GetBirthIterator() - 1)));
						particlePlaygroundTrail.SetColor(j, color);
					}
					else
					{
						particlePlaygroundTrail.SetColor(j, EvaluateColor(i, j));
					}
				}
			}
		}
	}
}
