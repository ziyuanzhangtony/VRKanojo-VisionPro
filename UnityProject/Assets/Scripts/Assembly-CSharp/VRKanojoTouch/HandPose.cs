using UnityEngine;

namespace VRKanojoTouch
{
	public class HandPose : MonoBehaviour
	{
		[SerializeField]
		private bool m_allowPointing;

		[SerializeField]
		private bool m_allowThumbsUp;

		[SerializeField]
		private HandPoseId m_poseId;

		[SerializeField]
		private HandPoseAttachType m_attachType;

		[SerializeField]
		private HandGripType m_gripType;

		public bool AllowPointing
		{
			get
			{
				return m_allowPointing;
			}
		}

		public bool AllowThumbsUp
		{
			get
			{
				return m_allowThumbsUp;
			}
		}

		public HandPoseId PoseId
		{
			get
			{
				return m_poseId;
			}
		}

		public HandPoseAttachType AttachType
		{
			get
			{
				return m_attachType;
			}
		}

		public HandGripType GripType
		{
			get
			{
				return m_gripType;
			}
		}
	}
}
