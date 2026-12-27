using System;
using UnityEngine;

namespace VRKanojoTouch
{
	public class VelocityTracker : MonoBehaviour
	{
		private struct Sample
		{
			public float Time;

			public float SquaredLinearSpeed;

			public Vector3 LinearVelocity;

			public Vector3 AngularVelocity;
		}

		public const float WINDOW_TIME = 1f / 90f;

		public const float WINDOW_EPSILON = 0.0001f;

		public const float LINEAR_SPEED_WINDOW = 4f / 45f;

		public const float LINEAR_VELOCITY_WINDOW = 2f / 45f;

		public const float ANGULAR_VELOCITY_WINDOW = 1f / 45f;

		public const int MAX_SAMPLES = 45;

		[SerializeField]
		private bool m_showGizmos = true;

		private int m_index = -1;

		private int m_count;

		private Sample[] m_samples = new Sample[45];

		private Vector3 m_position = Vector3.zero;

		private Quaternion m_rotation = Quaternion.identity;

		private Vector3 m_frameLinearVelocity = Vector3.zero;

		private Vector3 m_frameAngularVelocity = Vector3.zero;

		private Vector3 m_trackedLinearVelocity = Vector3.zero;

		private Vector3 m_trackedAngularVelocity = Vector3.zero;

		public Vector3 FrameAngularVelocity
		{
			get
			{
				return m_frameAngularVelocity;
			}
		}

		public Vector3 FrameLinearVelocity
		{
			get
			{
				return m_frameLinearVelocity;
			}
		}

		public Vector3 TrackedAngularVelocity
		{
			get
			{
				return m_trackedAngularVelocity;
			}
		}

		public Vector3 TrackedLinearVelocity
		{
			get
			{
				return m_trackedLinearVelocity;
			}
		}

		private void Awake()
		{
			m_position = base.transform.position;
			m_rotation = base.transform.rotation;
		}

		private void FixedUpdate()
		{
			Vector3 position = base.transform.position;
			Vector3 deltaPosition = position - m_position;
			m_position = position;
			Quaternion rotation = base.transform.rotation;
			Vector3 deltaRotation = DeltaRotation(rotation, m_rotation) * ((float)Math.PI / 180f);
			m_rotation = rotation;
			AddSample(deltaPosition, deltaRotation);
			m_frameLinearVelocity = m_samples[m_index].LinearVelocity;
			m_frameAngularVelocity = m_samples[m_index].AngularVelocity;
			m_trackedLinearVelocity = ComputeAverageLinearVelocity().normalized * ComputeMaxLinearSpeed();
			m_trackedAngularVelocity = ComputeAverageAngularVelocity();
		}

		private void OnDrawGizmos()
		{
			if (m_showGizmos)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawRay(base.transform.position, TrackedLinearVelocity);
			}
		}

		private Vector3 DeltaRotation(Quaternion final, Quaternion initial)
		{
			Vector3 eulerAngles = final.eulerAngles;
			Vector3 eulerAngles2 = initial.eulerAngles;
			return new Vector3(Mathf.DeltaAngle(eulerAngles2.x, eulerAngles.x), Mathf.DeltaAngle(eulerAngles2.y, eulerAngles.y), Mathf.DeltaAngle(eulerAngles2.z, eulerAngles.z));
		}

		private void AddSample(Vector3 deltaPosition, Vector3 deltaRotation)
		{
			m_index = (m_index + 1) % m_samples.Length;
			m_count = Mathf.Min(m_count + 1, m_samples.Length);
			float time = Time.time;
			Vector3 linearVelocity = deltaPosition / Time.deltaTime;
			Vector3 angularVelocity = deltaRotation / Time.deltaTime;
			m_samples[m_index] = new Sample
			{
				Time = time,
				LinearVelocity = linearVelocity,
				AngularVelocity = angularVelocity
			};
			m_samples[m_index].SquaredLinearSpeed = ComputeAverageLinearVelocity().sqrMagnitude;
		}

		private int Count()
		{
			return Mathf.Min(m_count, m_samples.Length);
		}

		private int IndexPrev(int index)
		{
			return (index != 0) ? (index - 1) : (m_count - 1);
		}

		private bool IsSampleValid(int index, float windowSize)
		{
			float num = Time.time - m_samples[index].Time;
			return windowSize - num >= 0.0001f || index == m_index;
		}

		private Vector3 ComputeAverageAngularVelocity()
		{
			int num = m_index;
			int num2 = Count();
			int num3 = 0;
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < num2; i++)
			{
				if (!IsSampleValid(num, 1f / 45f))
				{
					break;
				}
				num3++;
				zero += m_samples[num].AngularVelocity;
				num = IndexPrev(num);
			}
			if (num3 > 1)
			{
				zero /= (float)num3;
			}
			return zero;
		}

		private Vector3 ComputeAverageLinearVelocity()
		{
			int num = m_index;
			int num2 = Count();
			int num3 = 0;
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < num2; i++)
			{
				if (!IsSampleValid(num, 2f / 45f))
				{
					break;
				}
				num3++;
				zero += m_samples[num].LinearVelocity;
				num = IndexPrev(num);
			}
			if (num3 > 1)
			{
				zero /= (float)num3;
			}
			return zero;
		}

		private float ComputeMaxLinearSpeed()
		{
			int num = m_index;
			int num2 = Count();
			float num3 = 0f;
			for (int i = 0; i < num2; i++)
			{
				if (!IsSampleValid(num, 4f / 45f))
				{
					break;
				}
				num3 = Mathf.Max(num3, m_samples[num].SquaredLinearSpeed);
				num = IndexPrev(num);
			}
			return (!(num3 > Mathf.Epsilon)) ? 0f : Mathf.Sqrt(num3);
		}
	}
}
