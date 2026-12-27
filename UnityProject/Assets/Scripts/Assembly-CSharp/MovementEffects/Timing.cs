using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace MovementEffects
{
	public class Timing : MonoBehaviour
	{
		private class WaitingProcess
		{
			public class ProcessData
			{
				public IEnumerator<float> Task;

				public string Tag;

				public Segment Segment;
			}

			public Timing Instance;

			public IEnumerator<float> Trigger;

			public string TriggerTag;

			public bool Killed;

			public readonly List<ProcessData> Tasks = new List<ProcessData>();
		}

		private struct ProcessIndex
		{
			public Segment seg;

			public int i;
		}

		[CompilerGenerated]
		private sealed class _003C_StartWhenDone_003Ec__IteratorBF : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal WaitingProcess processData;

			internal int _0024PC;

			internal float _0024current;

			internal WaitingProcess _003C_0024_003EprocessData;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
					if (processData.Killed)
					{
						CloseWaitingProcess(processData);
						goto default;
					}
					if ((double)processData.Trigger.Current > processData.Instance.localTime)
					{
						_0024current = processData.Trigger.Current;
						_0024PC = 1;
						break;
					}
					goto case 1u;
				case 1u:
					if (processData.Killed)
					{
						CloseWaitingProcess(processData);
						goto default;
					}
					goto IL_00f4;
				case 2u:
					if (!processData.Killed)
					{
						goto IL_00f4;
					}
					CloseWaitingProcess(processData);
					goto default;
				default:
					{
						return false;
					}
					IL_00f4:
					if (processData.Trigger.MoveNext())
					{
						_0024current = processData.Trigger.Current;
						_0024PC = 2;
						break;
					}
					CloseWaitingProcess(processData);
					_0024PC = -1;
					goto default;
				}
				return true;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class _003C_StartWhenDone_003Ec__IteratorC0 : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal WWW www;

			internal IEnumerator<float> pausedProc;

			internal int _0024PC;

			internal float _0024current;

			internal WWW _003C_0024_003Ewww;

			internal IEnumerator<float> _003C_0024_003EpausedProc;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
				case 1u:
					if (!www.isDone)
					{
						_0024current = 0f;
						_0024PC = 1;
					}
					else
					{
						ReplacementFunction = delegate
						{
							return pausedProc;
						};
						_0024current = float.NaN;
						_0024PC = 2;
					}
					return true;
				case 2u:
					_0024PC = -1;
					break;
				}
				return false;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}

			internal IEnumerator<float> _003C_003Em__113(IEnumerator<float> P_0, Segment P_1, string P_2)
			{
				return pausedProc;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_StartWhenDone_003Ec__IteratorC1 : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal AsyncOperation operation;

			internal IEnumerator<float> pausedProc;

			internal int _0024PC;

			internal float _0024current;

			internal AsyncOperation _003C_0024_003Eoperation;

			internal IEnumerator<float> _003C_0024_003EpausedProc;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
				case 1u:
					if (!operation.isDone)
					{
						_0024current = 0f;
						_0024PC = 1;
					}
					else
					{
						ReplacementFunction = delegate
						{
							return pausedProc;
						};
						_0024current = float.NaN;
						_0024PC = 2;
					}
					return true;
				case 2u:
					_0024PC = -1;
					break;
				}
				return false;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}

			internal IEnumerator<float> _003C_003Em__114(IEnumerator<float> P_0, Segment P_1, string P_2)
			{
				return pausedProc;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_CallDelayBack_003Ec__IteratorC2<TRef> : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal float delay;

			internal TRef reference;

			internal Action<TRef> action;

			internal int _0024PC;

			internal float _0024current;

			internal float _003C_0024_003Edelay;

			internal TRef _003C_0024_003Ereference;

			internal Action<TRef> _003C_0024_003Eaction;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
					_0024current = (float)LocalTime + delay;
					_0024PC = 1;
					return true;
				case 1u:
					CallDelayed(reference, -1f, action);
					_0024PC = -1;
					break;
				}
				return false;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class _003C_CallDelayBack_003Ec__IteratorC3 : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal float delay;

			internal Action action;

			internal int _0024PC;

			internal float _0024current;

			internal float _003C_0024_003Edelay;

			internal Action _003C_0024_003Eaction;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
					_0024current = (float)LocalTime + delay;
					_0024PC = 1;
					return true;
				case 1u:
					CallDelayed(-1f, action);
					_0024PC = -1;
					break;
				}
				return false;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class _003C_CallContinuously_003Ec__IteratorC4 : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal double _003CstartTime_003E__0;

			internal float timeframe;

			internal float period;

			internal Action action;

			internal Action onDone;

			internal int _0024PC;

			internal float _0024current;

			internal float _003C_0024_003Etimeframe;

			internal float _003C_0024_003Eperiod;

			internal Action _003C_0024_003Eaction;

			internal Action _003C_0024_003EonDone;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
					_003CstartTime_003E__0 = LocalTime;
					goto IL_0059;
				case 1u:
					{
						action();
						goto IL_0059;
					}
					IL_0059:
					if (LocalTime <= _003CstartTime_003E__0 + (double)timeframe)
					{
						_0024current = WaitForSeconds(period);
						_0024PC = 1;
						return true;
					}
					if (onDone != null)
					{
						onDone();
					}
					_0024PC = -1;
					break;
				}
				return false;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class _003C_CallContinuously_003Ec__IteratorC5<T> : IDisposable, IEnumerator, IEnumerator<float>
		{
			internal double _003CstartTime_003E__0;

			internal float timeframe;

			internal float period;

			internal Action<T> action;

			internal T reference;

			internal Action<T> onDone;

			internal int _0024PC;

			internal float _0024current;

			internal float _003C_0024_003Etimeframe;

			internal float _003C_0024_003Eperiod;

			internal Action<T> _003C_0024_003Eaction;

			internal T _003C_0024_003Ereference;

			internal Action<T> _003C_0024_003EonDone;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 0u:
					_003CstartTime_003E__0 = LocalTime;
					goto IL_005f;
				case 1u:
					{
						action(reference);
						goto IL_005f;
					}
					IL_005f:
					if (LocalTime <= _003CstartTime_003E__0 + (double)timeframe)
					{
						_0024current = WaitForSeconds(period);
						_0024PC = 1;
						return true;
					}
					if (onDone != null)
					{
						onDone(reference);
					}
					_0024PC = -1;
					break;
				}
				return false;
			}

			[DebuggerHidden]
			public void Dispose()
			{
				_0024PC = -1;
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}
		}

		private const ushort FramesUntilMaintenance = 64;

		private const int ProcessArrayChunkSize = 128;

		public float TimeBetweenSlowUpdateCalls = 1f / 7f;

		public int NumberOfUpdateCoroutines;

		public int NumberOfFixedUpdateCoroutines;

		public int NumberOfLateUpdateCoroutines;

		public int NumberOfSlowUpdateCoroutines;

		public Action<Exception> OnError;

		public static Func<IEnumerator<float>, Segment, string, IEnumerator<float>> ReplacementFunction;

		private readonly List<WaitingProcess> _waitingProcesses = new List<WaitingProcess>();

		private readonly Queue<Exception> _exceptions = new Queue<Exception>();

		private bool _runningUpdate;

		private bool _runningFixedUpdate;

		private bool _runningLateUpdate;

		private bool _runningSlowUpdate;

		private int _nextUpdateProcessSlot;

		private int _nextLateUpdateProcessSlot;

		private int _nextFixedUpdateProcessSlot;

		private int _nextSlowUpdateProcessSlot;

		private double _lastUpdateTime;

		private double _lastLateUpdateTime;

		private double _lastFixedUpdateTime;

		private double _lastSlowUpdateTime;

		private ushort _framesSinceUpdate;

		private IEnumerator<float>[] UpdateProcesses = new IEnumerator<float>[512];

		private IEnumerator<float>[] LateUpdateProcesses = new IEnumerator<float>[128];

		private IEnumerator<float>[] FixedUpdateProcesses = new IEnumerator<float>[128];

		private IEnumerator<float>[] SlowUpdateProcesses = new IEnumerator<float>[128];

		private readonly Dictionary<ProcessIndex, string> ProcessTags = new Dictionary<ProcessIndex, string>();

		private readonly Dictionary<string, List<ProcessIndex>> TaggedProcesses = new Dictionary<string, List<ProcessIndex>>();

		[NonSerialized]
		public double localTime;

		[NonSerialized]
		public float deltaTime;

		private static Timing _instance;

		public static double LocalTime
		{
			get
			{
				return Instance.localTime;
			}
		}

		public static float DeltaTime
		{
			get
			{
				return Instance.deltaTime;
			}
		}

		public static Timing Instance
		{
			get
			{
				if (_instance == null || !_instance.gameObject)
				{
					GameObject gameObject = GameObject.Find("Movement Effects");
					Type type = Type.GetType("MovementEffects.Movement, MovementOverTime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null");
					if (gameObject == null)
					{
						GameObject gameObject2 = new GameObject();
						gameObject2.name = "Movement Effects";
						gameObject = gameObject2;
						if (type != null)
						{
							gameObject.AddComponent(type);
						}
						_instance = gameObject.AddComponent<Timing>();
					}
					else
					{
						if (type != null && gameObject.GetComponent(type) == null)
						{
							gameObject.AddComponent(type);
						}
						_instance = gameObject.GetComponent<Timing>() ?? gameObject.AddComponent<Timing>();
					}
				}
				return _instance;
			}
			set
			{
				_instance = value;
			}
		}

		private void Awake()
		{
			if (_instance == null)
			{
				_instance = this;
			}
			else
			{
				deltaTime = _instance.deltaTime;
			}
		}

		private void OnDestroy()
		{
			if (_instance == this)
			{
				_instance = null;
			}
		}

		private void Update()
		{
			if (_lastSlowUpdateTime + (double)TimeBetweenSlowUpdateCalls < (double)Time.realtimeSinceStartup && _nextSlowUpdateProcessSlot > 0)
			{
				ProcessIndex processIndex = new ProcessIndex
				{
					seg = Segment.SlowUpdate
				};
				_runningSlowUpdate = true;
				CalculateTimeValues(processIndex.seg);
				processIndex.i = 0;
				while (processIndex.i < _nextSlowUpdateProcessSlot)
				{
					if (SlowUpdateProcesses[processIndex.i] != null && !(Time.realtimeSinceStartup < SlowUpdateProcesses[processIndex.i].Current))
					{
						try
						{
							if (!SlowUpdateProcesses[processIndex.i].MoveNext())
							{
								SlowUpdateProcesses[processIndex.i] = null;
							}
							else if (SlowUpdateProcesses[processIndex.i] != null && float.IsNaN(SlowUpdateProcesses[processIndex.i].Current))
							{
								if (ReplacementFunction == null)
								{
									SlowUpdateProcesses[processIndex.i] = null;
								}
								else
								{
									SlowUpdateProcesses[processIndex.i] = ReplacementFunction(SlowUpdateProcesses[processIndex.i], processIndex.seg, (!ProcessTags.ContainsKey(processIndex)) ? null : ProcessTags[processIndex]);
									RemoveTag(processIndex);
									ReplacementFunction = null;
									processIndex.i--;
								}
							}
						}
						catch (Exception ex)
						{
							if (OnError != null)
							{
								OnError(ex);
							}
							else
							{
								_exceptions.Enqueue(ex);
							}
							SlowUpdateProcesses[processIndex.i] = null;
						}
					}
					processIndex.i++;
				}
				_runningSlowUpdate = false;
			}
			if (_nextUpdateProcessSlot > 0)
			{
				ProcessIndex processIndex2 = new ProcessIndex
				{
					seg = Segment.Update
				};
				_runningUpdate = true;
				CalculateTimeValues(processIndex2.seg);
				processIndex2.i = 0;
				while (processIndex2.i < _nextUpdateProcessSlot)
				{
					if (UpdateProcesses[processIndex2.i] != null && !(localTime < (double)UpdateProcesses[processIndex2.i].Current))
					{
						try
						{
							if (!UpdateProcesses[processIndex2.i].MoveNext())
							{
								UpdateProcesses[processIndex2.i] = null;
							}
							else if (UpdateProcesses[processIndex2.i] != null && float.IsNaN(UpdateProcesses[processIndex2.i].Current))
							{
								if (ReplacementFunction == null)
								{
									UpdateProcesses[processIndex2.i] = null;
								}
								else
								{
									UpdateProcesses[processIndex2.i] = ReplacementFunction(UpdateProcesses[processIndex2.i], processIndex2.seg, (!ProcessTags.ContainsKey(processIndex2)) ? null : ProcessTags[processIndex2]);
									RemoveTag(processIndex2);
									ReplacementFunction = null;
									processIndex2.i--;
								}
							}
						}
						catch (Exception ex2)
						{
							if (OnError != null)
							{
								OnError(ex2);
							}
							else
							{
								_exceptions.Enqueue(ex2);
							}
							UpdateProcesses[processIndex2.i] = null;
						}
					}
					processIndex2.i++;
				}
				_runningUpdate = false;
			}
			if (++_framesSinceUpdate > 64)
			{
				_framesSinceUpdate = 0;
				RemoveUnused();
			}
			if (_exceptions.Count > 0)
			{
				throw _exceptions.Dequeue();
			}
		}

		private void FixedUpdate()
		{
			if (_nextFixedUpdateProcessSlot > 0)
			{
				ProcessIndex processIndex = new ProcessIndex
				{
					seg = Segment.FixedUpdate
				};
				_runningFixedUpdate = true;
				CalculateTimeValues(processIndex.seg);
				processIndex.i = 0;
				while (processIndex.i < _nextFixedUpdateProcessSlot)
				{
					if (FixedUpdateProcesses[processIndex.i] != null && !(localTime < (double)FixedUpdateProcesses[processIndex.i].Current))
					{
						try
						{
							if (!FixedUpdateProcesses[processIndex.i].MoveNext())
							{
								FixedUpdateProcesses[processIndex.i] = null;
							}
							else if (FixedUpdateProcesses[processIndex.i] != null && float.IsNaN(FixedUpdateProcesses[processIndex.i].Current))
							{
								if (ReplacementFunction == null)
								{
									FixedUpdateProcesses[processIndex.i] = null;
								}
								else
								{
									FixedUpdateProcesses[processIndex.i] = ReplacementFunction(FixedUpdateProcesses[processIndex.i], processIndex.seg, (!ProcessTags.ContainsKey(processIndex)) ? null : ProcessTags[processIndex]);
									RemoveTag(processIndex);
									ReplacementFunction = null;
									processIndex.i--;
								}
							}
						}
						catch (Exception ex)
						{
							if (OnError != null)
							{
								OnError(ex);
							}
							else
							{
								_exceptions.Enqueue(ex);
							}
							FixedUpdateProcesses[processIndex.i] = null;
						}
					}
					processIndex.i++;
				}
				_runningFixedUpdate = false;
			}
			if (_exceptions.Count > 0)
			{
				throw _exceptions.Dequeue();
			}
		}

		private void LateUpdate()
		{
			if (_nextLateUpdateProcessSlot > 0)
			{
				ProcessIndex processIndex = new ProcessIndex
				{
					seg = Segment.LateUpdate
				};
				_runningLateUpdate = true;
				CalculateTimeValues(processIndex.seg);
				processIndex.i = 0;
				while (processIndex.i < _nextLateUpdateProcessSlot)
				{
					if (LateUpdateProcesses[processIndex.i] != null && !(localTime < (double)LateUpdateProcesses[processIndex.i].Current))
					{
						try
						{
							if (!LateUpdateProcesses[processIndex.i].MoveNext())
							{
								LateUpdateProcesses[processIndex.i] = null;
							}
							else if (LateUpdateProcesses[processIndex.i] != null && float.IsNaN(LateUpdateProcesses[processIndex.i].Current))
							{
								if (ReplacementFunction == null)
								{
									LateUpdateProcesses[processIndex.i] = null;
								}
								else
								{
									LateUpdateProcesses[processIndex.i] = ReplacementFunction(LateUpdateProcesses[processIndex.i], processIndex.seg, (!ProcessTags.ContainsKey(processIndex)) ? null : ProcessTags[processIndex]);
									RemoveTag(processIndex);
									ReplacementFunction = null;
									processIndex.i--;
								}
							}
						}
						catch (Exception ex)
						{
							if (OnError != null)
							{
								OnError(ex);
							}
							else
							{
								_exceptions.Enqueue(ex);
							}
							LateUpdateProcesses[processIndex.i] = null;
						}
					}
					processIndex.i++;
				}
				_runningLateUpdate = false;
			}
			if (_exceptions.Count > 0)
			{
				throw _exceptions.Dequeue();
			}
		}

		private void CalculateTimeValues(Segment segment)
		{
			switch (segment)
			{
			case Segment.Update:
				deltaTime = Time.deltaTime;
				_lastUpdateTime += deltaTime;
				localTime = _lastUpdateTime;
				break;
			case Segment.LateUpdate:
				deltaTime = Time.deltaTime;
				_lastLateUpdateTime += deltaTime;
				localTime = _lastLateUpdateTime;
				break;
			case Segment.FixedUpdate:
				deltaTime = Time.deltaTime;
				_lastFixedUpdateTime += deltaTime;
				localTime = _lastFixedUpdateTime;
				break;
			case Segment.SlowUpdate:
				deltaTime = Time.realtimeSinceStartup - (float)_lastSlowUpdateTime;
				localTime = (_lastSlowUpdateTime = Time.realtimeSinceStartup);
				break;
			}
		}

		public void ResetTimeCount()
		{
			localTime = 0.0;
			_lastUpdateTime = 0.0;
			_lastLateUpdateTime = 0.0;
			_lastFixedUpdateTime = 0.0;
		}

		public static void PauseCoroutines()
		{
			if (_instance != null)
			{
				_instance.PauseCoroutinesOnInstance();
			}
		}

		public void PauseCoroutinesOnInstance()
		{
			base.enabled = false;
		}

		public static void ResumeCoroutines()
		{
			if (_instance != null)
			{
				_instance.ResumeCoroutinesOnInstance();
			}
		}

		public void ResumeCoroutinesOnInstance()
		{
			base.enabled = true;
		}

		private void RemoveUnused()
		{
			ProcessIndex coindexFrom = default(ProcessIndex);
			ProcessIndex coindexTo = default(ProcessIndex);
			coindexFrom.seg = (coindexTo.seg = Segment.Update);
			coindexFrom.i = (coindexTo.i = 0);
			while (coindexFrom.i < _nextUpdateProcessSlot)
			{
				if (UpdateProcesses[coindexFrom.i] != null)
				{
					if (coindexFrom.i != coindexTo.i)
					{
						UpdateProcesses[coindexTo.i] = UpdateProcesses[coindexFrom.i];
						MoveTag(coindexFrom, coindexTo);
					}
					coindexTo.i++;
				}
				coindexFrom.i++;
			}
			coindexFrom.i = coindexTo.i;
			while (coindexFrom.i < _nextUpdateProcessSlot)
			{
				UpdateProcesses[coindexFrom.i] = null;
				coindexFrom.i++;
			}
			NumberOfUpdateCoroutines = (_nextUpdateProcessSlot = coindexTo.i);
			coindexFrom.seg = (coindexTo.seg = Segment.FixedUpdate);
			coindexFrom.i = (coindexTo.i = 0);
			while (coindexFrom.i < _nextFixedUpdateProcessSlot)
			{
				if (FixedUpdateProcesses[coindexFrom.i] != null)
				{
					if (coindexFrom.i != coindexTo.i)
					{
						FixedUpdateProcesses[coindexTo.i] = FixedUpdateProcesses[coindexFrom.i];
						MoveTag(coindexFrom, coindexTo);
					}
					coindexTo.i++;
				}
				coindexFrom.i++;
			}
			coindexFrom.i = coindexTo.i;
			while (coindexFrom.i < _nextFixedUpdateProcessSlot)
			{
				FixedUpdateProcesses[coindexFrom.i] = null;
				coindexFrom.i++;
			}
			NumberOfFixedUpdateCoroutines = (_nextFixedUpdateProcessSlot = coindexTo.i);
			coindexFrom.seg = (coindexTo.seg = Segment.LateUpdate);
			coindexFrom.i = (coindexTo.i = 0);
			while (coindexFrom.i < _nextLateUpdateProcessSlot)
			{
				if (LateUpdateProcesses[coindexFrom.i] != null)
				{
					if (coindexFrom.i != coindexTo.i)
					{
						LateUpdateProcesses[coindexTo.i] = LateUpdateProcesses[coindexFrom.i];
						MoveTag(coindexFrom, coindexTo);
					}
					coindexTo.i++;
				}
				coindexFrom.i++;
			}
			coindexFrom.i = coindexTo.i;
			while (coindexFrom.i < _nextLateUpdateProcessSlot)
			{
				LateUpdateProcesses[coindexFrom.i] = null;
				coindexFrom.i++;
			}
			NumberOfLateUpdateCoroutines = (_nextLateUpdateProcessSlot = coindexTo.i);
			coindexFrom.seg = (coindexTo.seg = Segment.SlowUpdate);
			coindexFrom.i = (coindexTo.i = 0);
			while (coindexFrom.i < _nextSlowUpdateProcessSlot)
			{
				if (SlowUpdateProcesses[coindexFrom.i] != null)
				{
					if (coindexFrom.i != coindexTo.i)
					{
						SlowUpdateProcesses[coindexTo.i] = SlowUpdateProcesses[coindexFrom.i];
						MoveTag(coindexFrom, coindexTo);
					}
					coindexTo.i++;
				}
				coindexFrom.i++;
			}
			coindexFrom.i = coindexTo.i;
			while (coindexFrom.i < _nextSlowUpdateProcessSlot)
			{
				SlowUpdateProcesses[coindexFrom.i] = null;
				coindexFrom.i++;
			}
			NumberOfSlowUpdateCoroutines = (_nextSlowUpdateProcessSlot = coindexTo.i);
		}

		private void AddTag(string tag, ProcessIndex coindex)
		{
			if (ProcessTags.ContainsKey(coindex))
			{
				Debug.Log(string.Concat("collision! ", coindex.seg, ", ", coindex.i));
				ProcessTags.Remove(coindex);
			}
			ProcessTags.Add(coindex, tag);
			if (TaggedProcesses.ContainsKey(tag))
			{
				TaggedProcesses[tag].Add(coindex);
				return;
			}
			TaggedProcesses.Add(tag, new List<ProcessIndex> { coindex });
		}

		private string RemoveTag(ProcessIndex coindex)
		{
			if (ProcessTags.ContainsKey(coindex))
			{
				string text = ProcessTags[coindex];
				if (TaggedProcesses[text].Count > 1)
				{
					TaggedProcesses[text].Remove(coindex);
				}
				else
				{
					TaggedProcesses.Remove(text);
				}
				ProcessTags.Remove(coindex);
				return text;
			}
			return null;
		}

		private void MoveTag(ProcessIndex coindexFrom, ProcessIndex coindexTo)
		{
			if (ProcessTags.ContainsKey(coindexFrom))
			{
				string text = ProcessTags[coindexFrom];
				if (ProcessTags.ContainsKey(coindexTo))
				{
					ProcessTags[coindexTo] = ProcessTags[coindexFrom];
				}
				else
				{
					ProcessTags.Add(coindexTo, text);
				}
				ProcessTags.Remove(coindexFrom);
				TaggedProcesses[text].Remove(coindexFrom);
				TaggedProcesses[text].Add(coindexTo);
			}
		}

		public static IEnumerator<float> RunCoroutine(IEnumerator<float> coroutine)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = Instance.RunCoroutineOnInstance(coroutine, Segment.Update, null);
			}
			return result;
		}

		public static IEnumerator<float> RunCoroutine(IEnumerator<float> coroutine, string tag)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = Instance.RunCoroutineOnInstance(coroutine, Segment.Update, tag);
			}
			return result;
		}

		public static IEnumerator<float> RunCoroutine(IEnumerator<float> coroutine, Segment timing)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = Instance.RunCoroutineOnInstance(coroutine, timing);
			}
			return result;
		}

		public static IEnumerator<float> RunCoroutine(IEnumerator<float> coroutine, Segment timing, string tag)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = Instance.RunCoroutineOnInstance(coroutine, timing, tag);
			}
			return result;
		}

		public IEnumerator<float> RunCoroutineOnInstance(IEnumerator<float> coroutine)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = RunCoroutineOnInstance(coroutine, Segment.Update, null);
			}
			return result;
		}

		public IEnumerator<float> RunCoroutineOnInstance(IEnumerator<float> coroutine, string tag)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = RunCoroutineOnInstance(coroutine, Segment.Update, tag);
			}
			return result;
		}

		public IEnumerator<float> RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment timing)
		{
			IEnumerator<float> result;
			if (coroutine == null)
			{
				IEnumerator<float> enumerator = null;
				result = enumerator;
			}
			else
			{
				result = RunCoroutineOnInstance(coroutine, timing, null);
			}
			return result;
		}

		public IEnumerator<float> RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment timing, string tag)
		{
			if (coroutine == null)
			{
				return null;
			}
			ProcessIndex coindex = default(ProcessIndex);
			switch (timing)
			{
			case Segment.Update:
				coindex.seg = Segment.Update;
				if (_nextUpdateProcessSlot >= UpdateProcesses.Length)
				{
					IEnumerator<float>[] updateProcesses = UpdateProcesses;
					UpdateProcesses = new IEnumerator<float>[UpdateProcesses.Length + 128];
					for (int k = 0; k < updateProcesses.Length; k++)
					{
						UpdateProcesses[k] = updateProcesses[k];
					}
				}
				coindex.i = _nextUpdateProcessSlot++;
				UpdateProcesses[coindex.i] = coroutine;
				if (tag != null)
				{
					AddTag(tag, coindex);
				}
				if (!_runningUpdate)
				{
					try
					{
						_runningUpdate = true;
						if (!UpdateProcesses[coindex.i].MoveNext())
						{
							UpdateProcesses[coindex.i] = null;
						}
						else if (UpdateProcesses[coindex.i] != null && float.IsNaN(UpdateProcesses[coindex.i].Current))
						{
							if (ReplacementFunction == null)
							{
								UpdateProcesses[coindex.i] = null;
							}
							else
							{
								UpdateProcesses[coindex.i] = ReplacementFunction(UpdateProcesses[coindex.i], timing, tag);
								ReplacementFunction = null;
								RemoveTag(coindex);
								if (UpdateProcesses[coindex.i] != null)
								{
									UpdateProcesses[coindex.i].MoveNext();
								}
							}
						}
					}
					catch (Exception ex3)
					{
						if (OnError != null)
						{
							OnError(ex3);
						}
						else
						{
							_exceptions.Enqueue(ex3);
						}
						UpdateProcesses[coindex.i] = null;
					}
					finally
					{
						_runningUpdate = false;
					}
				}
				return coroutine;
			case Segment.FixedUpdate:
				coindex.seg = Segment.FixedUpdate;
				if (_nextFixedUpdateProcessSlot >= FixedUpdateProcesses.Length)
				{
					IEnumerator<float>[] fixedUpdateProcesses = FixedUpdateProcesses;
					FixedUpdateProcesses = new IEnumerator<float>[FixedUpdateProcesses.Length + 128];
					for (int j = 0; j < fixedUpdateProcesses.Length; j++)
					{
						FixedUpdateProcesses[j] = fixedUpdateProcesses[j];
					}
				}
				coindex.i = _nextFixedUpdateProcessSlot++;
				FixedUpdateProcesses[coindex.i] = coroutine;
				if (tag != null)
				{
					AddTag(tag, coindex);
				}
				if (!_runningFixedUpdate)
				{
					try
					{
						_runningFixedUpdate = true;
						if (!FixedUpdateProcesses[coindex.i].MoveNext())
						{
							FixedUpdateProcesses[coindex.i] = null;
						}
						else if (FixedUpdateProcesses[coindex.i] != null && float.IsNaN(FixedUpdateProcesses[coindex.i].Current))
						{
							if (ReplacementFunction == null)
							{
								FixedUpdateProcesses[coindex.i] = null;
							}
							else
							{
								FixedUpdateProcesses[coindex.i] = ReplacementFunction(FixedUpdateProcesses[coindex.i], timing, tag);
								ReplacementFunction = null;
								RemoveTag(coindex);
								if (FixedUpdateProcesses[coindex.i] != null)
								{
									FixedUpdateProcesses[coindex.i].MoveNext();
								}
							}
						}
					}
					catch (Exception ex2)
					{
						if (OnError != null)
						{
							OnError(ex2);
						}
						else
						{
							_exceptions.Enqueue(ex2);
						}
						FixedUpdateProcesses[coindex.i] = null;
					}
					finally
					{
						_runningFixedUpdate = false;
					}
				}
				return coroutine;
			case Segment.LateUpdate:
				coindex.seg = Segment.LateUpdate;
				if (_nextLateUpdateProcessSlot >= LateUpdateProcesses.Length)
				{
					IEnumerator<float>[] lateUpdateProcesses = LateUpdateProcesses;
					LateUpdateProcesses = new IEnumerator<float>[LateUpdateProcesses.Length + 128];
					for (int l = 0; l < lateUpdateProcesses.Length; l++)
					{
						LateUpdateProcesses[l] = lateUpdateProcesses[l];
					}
				}
				coindex.i = _nextLateUpdateProcessSlot++;
				LateUpdateProcesses[coindex.i] = coroutine;
				if (tag != null)
				{
					AddTag(tag, coindex);
				}
				if (!_runningLateUpdate)
				{
					try
					{
						_runningLateUpdate = true;
						if (!LateUpdateProcesses[coindex.i].MoveNext())
						{
							LateUpdateProcesses[coindex.i] = null;
						}
						else if (LateUpdateProcesses[coindex.i] != null && float.IsNaN(LateUpdateProcesses[coindex.i].Current))
						{
							if (ReplacementFunction == null)
							{
								LateUpdateProcesses[coindex.i] = null;
							}
							else
							{
								LateUpdateProcesses[coindex.i] = ReplacementFunction(LateUpdateProcesses[coindex.i], timing, tag);
								ReplacementFunction = null;
								RemoveTag(coindex);
								if (LateUpdateProcesses[coindex.i] != null)
								{
									LateUpdateProcesses[coindex.i].MoveNext();
								}
							}
						}
					}
					catch (Exception ex4)
					{
						if (OnError != null)
						{
							OnError(ex4);
						}
						else
						{
							_exceptions.Enqueue(ex4);
						}
						LateUpdateProcesses[coindex.i] = null;
					}
					finally
					{
						_runningLateUpdate = false;
					}
				}
				return coroutine;
			case Segment.SlowUpdate:
				coindex.seg = Segment.SlowUpdate;
				if (_nextSlowUpdateProcessSlot >= SlowUpdateProcesses.Length)
				{
					IEnumerator<float>[] slowUpdateProcesses = SlowUpdateProcesses;
					SlowUpdateProcesses = new IEnumerator<float>[SlowUpdateProcesses.Length + 128];
					for (int i = 0; i < slowUpdateProcesses.Length; i++)
					{
						SlowUpdateProcesses[i] = slowUpdateProcesses[i];
					}
				}
				coindex.i = _nextSlowUpdateProcessSlot++;
				SlowUpdateProcesses[coindex.i] = coroutine;
				if (tag != null)
				{
					AddTag(tag, coindex);
				}
				if (!_runningSlowUpdate)
				{
					try
					{
						_runningSlowUpdate = true;
						if (!SlowUpdateProcesses[coindex.i].MoveNext())
						{
							SlowUpdateProcesses[coindex.i] = null;
						}
						else if (SlowUpdateProcesses[coindex.i] != null && float.IsNaN(SlowUpdateProcesses[coindex.i].Current))
						{
							if (ReplacementFunction == null)
							{
								SlowUpdateProcesses[coindex.i] = null;
							}
							else
							{
								SlowUpdateProcesses[coindex.i] = ReplacementFunction(SlowUpdateProcesses[coindex.i], timing, tag);
								ReplacementFunction = null;
								RemoveTag(coindex);
								if (SlowUpdateProcesses[coindex.i] != null)
								{
									SlowUpdateProcesses[coindex.i].MoveNext();
								}
							}
						}
					}
					catch (Exception ex)
					{
						if (OnError != null)
						{
							OnError(ex);
						}
						else
						{
							_exceptions.Enqueue(ex);
						}
						SlowUpdateProcesses[coindex.i] = null;
					}
					finally
					{
						_runningSlowUpdate = false;
					}
				}
				return coroutine;
			default:
				return null;
			}
		}

		private void KillCoindex(ProcessIndex coindex)
		{
			switch (coindex.seg)
			{
			case Segment.Update:
				UpdateProcesses[coindex.i] = null;
				break;
			case Segment.FixedUpdate:
				FixedUpdateProcesses[coindex.i] = null;
				break;
			case Segment.LateUpdate:
				LateUpdateProcesses[coindex.i] = null;
				break;
			case Segment.SlowUpdate:
				SlowUpdateProcesses[coindex.i] = null;
				break;
			}
		}

		private bool HandleMatches(IEnumerator<float> handle, ProcessIndex coindex)
		{
			switch (coindex.seg)
			{
			case Segment.Update:
				return UpdateProcesses[coindex.i] == handle;
			case Segment.FixedUpdate:
				return FixedUpdateProcesses[coindex.i] == handle;
			case Segment.LateUpdate:
				return LateUpdateProcesses[coindex.i] == handle;
			case Segment.SlowUpdate:
				return SlowUpdateProcesses[coindex.i] == handle;
			default:
				return false;
			}
		}

		public static void KillAllCoroutines()
		{
			if (_instance != null)
			{
				_instance.KillAllCoroutinesOnInstance();
			}
		}

		public void KillAllCoroutinesOnInstance()
		{
			UpdateProcesses = new IEnumerator<float>[512];
			NumberOfUpdateCoroutines = 0;
			_nextUpdateProcessSlot = 0;
			LateUpdateProcesses = new IEnumerator<float>[128];
			NumberOfLateUpdateCoroutines = 0;
			_nextLateUpdateProcessSlot = 0;
			FixedUpdateProcesses = new IEnumerator<float>[128];
			NumberOfFixedUpdateCoroutines = 0;
			_nextFixedUpdateProcessSlot = 0;
			SlowUpdateProcesses = new IEnumerator<float>[128];
			NumberOfSlowUpdateCoroutines = 0;
			_nextSlowUpdateProcessSlot = 0;
			ProcessTags.Clear();
			TaggedProcesses.Clear();
			_waitingProcesses.Clear();
			_exceptions.Clear();
			ResetTimeCount();
		}

		public static int KillCoroutines(IEnumerator<float> coroutine)
		{
			return (!(_instance == null)) ? _instance.KillCoroutinesOnInstance(coroutine) : 0;
		}

		public int KillCoroutinesOnInstance(IEnumerator<float> coroutine)
		{
			int num = 0;
			for (int i = 0; i < _nextUpdateProcessSlot; i++)
			{
				if (UpdateProcesses[i] == coroutine)
				{
					UpdateProcesses[i] = null;
					num++;
				}
			}
			for (int j = 0; j < _nextFixedUpdateProcessSlot; j++)
			{
				if (FixedUpdateProcesses[j] == coroutine)
				{
					FixedUpdateProcesses[j] = null;
					num++;
				}
			}
			for (int k = 0; k < _nextLateUpdateProcessSlot; k++)
			{
				if (LateUpdateProcesses[k] == coroutine)
				{
					LateUpdateProcesses[k] = null;
					num++;
				}
			}
			for (int l = 0; l < _nextSlowUpdateProcessSlot; l++)
			{
				if (SlowUpdateProcesses[l] == coroutine)
				{
					SlowUpdateProcesses[l] = null;
					num++;
				}
			}
			for (int m = 0; m < _waitingProcesses.Count; m++)
			{
				if (_waitingProcesses[m].Trigger == coroutine && !_waitingProcesses[m].Killed)
				{
					_waitingProcesses[m].Killed = true;
					num++;
				}
				for (int n = 0; n < _waitingProcesses[m].Tasks.Count; n++)
				{
					if (_waitingProcesses[m].Tasks[n].Task == coroutine)
					{
						_waitingProcesses[m].Tasks[n].Task = null;
						num++;
					}
				}
			}
			return num;
		}

		public static int KillCoroutines(string tag)
		{
			return (!(_instance == null)) ? _instance.KillCoroutinesOnInstance(tag) : 0;
		}

		public int KillCoroutinesOnInstance(string tag)
		{
			int num = 0;
			if (TaggedProcesses.ContainsKey(tag))
			{
				foreach (ProcessIndex item in TaggedProcesses[tag])
				{
					KillCoindex(item);
					ProcessTags.Remove(item);
					num++;
				}
				TaggedProcesses.Remove(tag);
			}
			for (int i = 0; i < _waitingProcesses.Count; i++)
			{
				if (_waitingProcesses[i].TriggerTag == tag && !_waitingProcesses[i].Killed)
				{
					_waitingProcesses[i].Killed = true;
					num++;
				}
				for (int j = 0; j < _waitingProcesses[i].Tasks.Count; j++)
				{
					if (_waitingProcesses[i].Tasks[j].Tag == tag)
					{
						_waitingProcesses[i].Tasks[j].Task = null;
						num++;
					}
				}
			}
			return num;
		}

		public static int KillAllCoroutines(IEnumerator<float> coroutine, string tag)
		{
			return (!(_instance == null)) ? _instance.KillAllCoroutinesOnInstance(coroutine, tag) : 0;
		}

		public int KillAllCoroutinesOnInstance(IEnumerator<float> coroutine, string tag)
		{
			int num = 0;
			if (TaggedProcesses.ContainsKey(tag))
			{
				foreach (ProcessIndex item in TaggedProcesses[tag])
				{
					if (HandleMatches(coroutine, item))
					{
						KillCoindex(item);
						ProcessTags.Remove(item);
						num++;
					}
				}
				if (num == TaggedProcesses[tag].Count)
				{
					TaggedProcesses.Remove(tag);
				}
			}
			for (int i = 0; i < _waitingProcesses.Count; i++)
			{
				if (_waitingProcesses[i].Trigger == coroutine && _waitingProcesses[i].TriggerTag == tag && !_waitingProcesses[i].Killed)
				{
					_waitingProcesses[i].Killed = true;
					num++;
				}
				for (int j = 0; j < _waitingProcesses[i].Tasks.Count; j++)
				{
					if (_waitingProcesses[i].Tasks[j].Task == coroutine && _waitingProcesses[i].Tasks[j].Tag == tag)
					{
						_waitingProcesses[i].Tasks[j].Task = null;
						num++;
					}
				}
			}
			return num;
		}

		public static float WaitUntilDone(IEnumerator<float> otherCoroutine)
		{
			return WaitUntilDone(otherCoroutine, true, Instance);
		}

		public static float WaitUntilDone(IEnumerator<float> otherCoroutine, bool warnOnIssue)
		{
			return WaitUntilDone(otherCoroutine, warnOnIssue, Instance);
		}

		public static float WaitUntilDone(IEnumerator<float> otherCoroutine, bool warnOnIssue, Timing instance)
		{
			if (instance == null || !instance.gameObject)
			{
				throw new ArgumentNullException();
			}
			if (otherCoroutine == null)
			{
				if (warnOnIssue)
				{
					throw new ArgumentNullException();
				}
				return -1f;
			}
			for (int i = 0; i < instance._waitingProcesses.Count; i++)
			{
				if (instance._waitingProcesses[i].Trigger == otherCoroutine)
				{
					WaitingProcess proc = instance._waitingProcesses[i];
					ReplacementFunction = (IEnumerator<float> input, Segment segment, string tag) =>
					{
						proc.Tasks.Add(new WaitingProcess.ProcessData
						{
							Task = input,
							Tag = tag,
							Segment = segment
						});
						return (IEnumerator<float>)null;
					};
					return float.NaN;
				}
				for (int num = 0; num < instance._waitingProcesses[i].Tasks.Count; num++)
				{
					if (instance._waitingProcesses[i].Tasks[num].Task == otherCoroutine)
					{
						WaitingProcess proc2 = new WaitingProcess
						{
							Instance = instance,
							Trigger = otherCoroutine
						};
						instance._waitingProcesses[i].Tasks[num].Task = _StartWhenDone(proc2);
						ReplacementFunction = (IEnumerator<float> input, Segment segment, string tag) =>
						{
							proc2.Tasks.Add(new WaitingProcess.ProcessData
							{
								Task = input,
								Tag = tag,
								Segment = segment
							});
							instance._waitingProcesses.Add(proc2);
							return (IEnumerator<float>)null;
						};
						return float.NaN;
					}
				}
			}
			WaitingProcess newProcess = new WaitingProcess
			{
				Instance = instance,
				Trigger = otherCoroutine
			};
			if (instance.ReplaceCoroutine(otherCoroutine, _StartWhenDone(newProcess), out newProcess.TriggerTag))
			{
				ReplacementFunction = (IEnumerator<float> input, Segment segment, string tag) =>
				{
					newProcess.Tasks.Add(new WaitingProcess.ProcessData
					{
						Task = input,
						Tag = tag,
						Segment = segment
					});
					instance._waitingProcesses.Add(newProcess);
					return (IEnumerator<float>)null;
				};
				return float.NaN;
			}
			if (warnOnIssue)
			{
				Debug.LogWarning("WaitUntilDone cannot hold: The coroutine instance that was passed in was not found.\n" + otherCoroutine);
			}
			return -1f;
		}

		[DebuggerHidden]
		private static IEnumerator<float> _StartWhenDone(WaitingProcess processData)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_StartWhenDone_003Ec__IteratorBF obj = new _003C_StartWhenDone_003Ec__IteratorBF();
			obj.processData = processData;
			obj._003C_0024_003EprocessData = processData;
			return obj;
		}

		private static void CloseWaitingProcess(WaitingProcess processData)
		{
			processData.Instance._waitingProcesses.Remove(processData);
			foreach (WaitingProcess.ProcessData task in processData.Tasks)
			{
				processData.Instance.RunCoroutineOnInstance(task.Task, task.Segment, task.Tag);
			}
		}

		private bool ReplaceCoroutine(IEnumerator<float> coroutine, IEnumerator<float> replacement, out string tagFound)
		{
			ProcessIndex coindex = default(ProcessIndex);
			coindex.i = 0;
			while (coindex.i < _nextUpdateProcessSlot)
			{
				if (UpdateProcesses[coindex.i] == coroutine)
				{
					coindex.seg = Segment.Update;
					UpdateProcesses[coindex.i] = replacement;
					tagFound = RemoveTag(coindex);
					return true;
				}
				coindex.i++;
			}
			coindex.i = 0;
			while (coindex.i < _nextFixedUpdateProcessSlot)
			{
				if (FixedUpdateProcesses[coindex.i] == coroutine)
				{
					coindex.seg = Segment.FixedUpdate;
					FixedUpdateProcesses[coindex.i] = replacement;
					tagFound = RemoveTag(coindex);
					return true;
				}
				coindex.i++;
			}
			coindex.i = 0;
			while (coindex.i < _nextLateUpdateProcessSlot)
			{
				if (LateUpdateProcesses[coindex.i] == coroutine)
				{
					coindex.seg = Segment.LateUpdate;
					LateUpdateProcesses[coindex.i] = replacement;
					tagFound = RemoveTag(coindex);
					return true;
				}
				coindex.i++;
			}
			coindex.i = 0;
			while (coindex.i < _nextSlowUpdateProcessSlot)
			{
				if (SlowUpdateProcesses[coindex.i] == coroutine)
				{
					coindex.seg = Segment.SlowUpdate;
					SlowUpdateProcesses[coindex.i] = replacement;
					tagFound = RemoveTag(coindex);
					return true;
				}
				coindex.i++;
			}
			tagFound = null;
			return false;
		}

		public static float WaitUntilDone(WWW wwwObject)
		{
			ReplacementFunction = (IEnumerator<float> input, Segment timing, string tag) => _StartWhenDone(wwwObject, input);
			return float.NaN;
		}

		[DebuggerHidden]
		private static IEnumerator<float> _StartWhenDone(WWW www, IEnumerator<float> pausedProc)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_StartWhenDone_003Ec__IteratorC0 obj = new _003C_StartWhenDone_003Ec__IteratorC0();
			obj.www = www;
			obj.pausedProc = pausedProc;
			obj._003C_0024_003Ewww = www;
			obj._003C_0024_003EpausedProc = pausedProc;
			return obj;
		}

		public static float WaitUntilDone(AsyncOperation operation)
		{
			ReplacementFunction = (IEnumerator<float> input, Segment timing, string tag) => _StartWhenDone(operation, input);
			return float.NaN;
		}

		[DebuggerHidden]
		private static IEnumerator<float> _StartWhenDone(AsyncOperation operation, IEnumerator<float> pausedProc)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_StartWhenDone_003Ec__IteratorC1 obj = new _003C_StartWhenDone_003Ec__IteratorC1();
			obj.operation = operation;
			obj.pausedProc = pausedProc;
			obj._003C_0024_003Eoperation = operation;
			obj._003C_0024_003EpausedProc = pausedProc;
			return obj;
		}

		public static float WaitForSeconds(float waitTime)
		{
			if (float.IsNaN(waitTime))
			{
				waitTime = 0f;
			}
			return (float)LocalTime + waitTime;
		}

		public static float WaitForSeconds(float waitTime, Timing instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException();
			}
			if (float.IsNaN(waitTime))
			{
				waitTime = 0f;
			}
			return (float)instance.localTime + waitTime;
		}

		public static void CallDelayed<TRef>(TRef reference, float delay, Action<TRef> action)
		{
			if (action != null)
			{
				if (delay >= -0.0001f)
				{
					RunCoroutine(_CallDelayBack(reference, delay, action));
				}
				else
				{
					action(reference);
				}
			}
		}

		[DebuggerHidden]
		private static IEnumerator<float> _CallDelayBack<TRef>(TRef reference, float delay, Action<TRef> action)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_CallDelayBack_003Ec__IteratorC2<TRef> obj = new _003C_CallDelayBack_003Ec__IteratorC2<TRef>();
			obj.delay = delay;
			obj.reference = reference;
			obj.action = action;
			obj._003C_0024_003Edelay = delay;
			obj._003C_0024_003Ereference = reference;
			obj._003C_0024_003Eaction = action;
			return obj;
		}

		public static void CallDelayed(float delay, Action action)
		{
			if (action != null)
			{
				if (delay >= -0.0001f)
				{
					RunCoroutine(_CallDelayBack(delay, action));
				}
				else
				{
					action();
				}
			}
		}

		[DebuggerHidden]
		private static IEnumerator<float> _CallDelayBack(float delay, Action action)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_CallDelayBack_003Ec__IteratorC3 obj = new _003C_CallDelayBack_003Ec__IteratorC3();
			obj.delay = delay;
			obj.action = action;
			obj._003C_0024_003Edelay = delay;
			obj._003C_0024_003Eaction = action;
			return obj;
		}

		public static void CallPeriodically(float timeframe, float period, Action action, Action onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(timeframe, period, action, onDone), Segment.Update);
			}
		}

		public static void CallPeriodically(float timeframe, float period, Action action, Segment timing, Action onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(timeframe, period, action, onDone), timing);
			}
		}

		public static void CallContinuously(float timeframe, Action action, Action onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(timeframe, 0f, action, onDone), Segment.Update);
			}
		}

		public static void CallContinuously(float timeframe, Action action, Segment timing, Action onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(timeframe, 0f, action, onDone), timing);
			}
		}

		[DebuggerHidden]
		private static IEnumerator<float> _CallContinuously(float timeframe, float period, Action action, Action onDone)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_CallContinuously_003Ec__IteratorC4 obj = new _003C_CallContinuously_003Ec__IteratorC4();
			obj.timeframe = timeframe;
			obj.period = period;
			obj.action = action;
			obj.onDone = onDone;
			obj._003C_0024_003Etimeframe = timeframe;
			obj._003C_0024_003Eperiod = period;
			obj._003C_0024_003Eaction = action;
			obj._003C_0024_003EonDone = onDone;
			return obj;
		}

		public static void CallPeriodically<T>(T reference, float timeframe, float period, Action<T> action, Action<T> onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(reference, timeframe, period, action, onDone), Segment.Update);
			}
		}

		public static void CallPeriodically<T>(T reference, float timeframe, float period, Action<T> action, Segment timing, Action<T> onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(reference, timeframe, period, action, onDone), timing);
			}
		}

		public static void CallContinuously<T>(T reference, float timeframe, Action<T> action, Action<T> onDone = null)
		{
			RunCoroutine(_CallContinuously(reference, 0f, timeframe, action, onDone), Segment.Update);
		}

		public static void CallContinuously<T>(T reference, float timeframe, float period, Action<T> action, Segment timing, Action<T> onDone = null)
		{
			if (action != null)
			{
				RunCoroutine(_CallContinuously(reference, timeframe, 0f, action, onDone), timing);
			}
		}

		[DebuggerHidden]
		private static IEnumerator<float> _CallContinuously<T>(T reference, float timeframe, float period, Action<T> action, Action<T> onDone = null)
		{
			//yield-return decompiler failed: Could not find currentField
			_003C_CallContinuously_003Ec__IteratorC5<T> obj = new _003C_CallContinuously_003Ec__IteratorC5<T>();
			obj.timeframe = timeframe;
			obj.period = period;
			obj.action = action;
			obj.reference = reference;
			obj.onDone = onDone;
			obj._003C_0024_003Etimeframe = timeframe;
			obj._003C_0024_003Eperiod = period;
			obj._003C_0024_003Eaction = action;
			obj._003C_0024_003Ereference = reference;
			obj._003C_0024_003EonDone = onDone;
			return obj;
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.")]
		public new Coroutine StartCoroutine(IEnumerator routine)
		{
			return base.StartCoroutine(routine);
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.")]
		public new Coroutine StartCoroutine(string methodName, object value)
		{
			return base.StartCoroutine(methodName, value);
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.")]
		public new Coroutine StartCoroutine(string methodName)
		{
			return base.StartCoroutine(methodName);
		}

		[Obsolete("Unity coroutine function, use RunCoroutine instead.")]
		public new Coroutine StartCoroutine_Auto(IEnumerator routine)
		{
			return base.StartCoroutine_Auto(routine);
		}

		[Obsolete("Unity coroutine function, use KillCoroutine instead.")]
		public new void StopCoroutine(string methodName)
		{
			base.StopCoroutine(methodName);
		}

		[Obsolete("Unity coroutine function, use KillCoroutine instead.")]
		public new void StopCoroutine(IEnumerator routine)
		{
			base.StopCoroutine(routine);
		}

		[Obsolete("Unity coroutine function, use KillCoroutine instead.")]
		public new void StopCoroutine(Coroutine routine)
		{
			base.StopCoroutine(routine);
		}

		[Obsolete("Unity coroutine function, use KillAllCoroutines instead.")]
		public new void StopAllCoroutines()
		{
			base.StopAllCoroutines();
		}
	}
}
