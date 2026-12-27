using System.Collections.Generic;
using Manager;
using UnityEngine;
using Valve.VR;

namespace VRKanojoTouch
{
	public class TrackedController : MonoBehaviour
	{
		public const float TRIGGER_DEBOUNCE_TIME = 0.05f;

		public const float THUMB_DEBOUNCE_TIME = 0.15f;

		private const int VibrationSampleRate = 320;

		public static int m_activeNo = 0;

		private static TrackedController[] m_cachedControllers = new TrackedController[2];

		[SerializeField]
		private Hand.HANDEDNESS handedness;

		[SerializeField]
		private Transform oculusTrackObj;

		private OVRInput.Controller m_controllerType;

		[SerializeField]
		private SteamVR_TrackedObject viveTrackObj;

		private bool m_point;

		private bool m_thumbsUp;

		private float m_lastPoint = -1f;

		private float m_lastNonPoint = -1f;

		private float m_lastThumb = -1f;

		private float m_lastNonThumb = -1f;

		private ushort[] viveVibData;

		private float viveVibTimer;

		private Vector2 nowSwipeMove;

		private List<Log2D> swipeLogs = new List<Log2D>();

		private float swipeLogTime = 0.25f;

		private float swipeMin = 2.5f;

		private float swipeRate = 0.1f;

		private bool prevTouchPad;

		public Transform TrackTrans { get; private set; }

		public bool IsActiveTracking { get; private set; }

		private bool IsLeft
		{
			get
			{
				return handedness == Hand.HANDEDNESS.L;
			}
		}

		public bool IsPoint
		{
			get
			{
				return m_point;
			}
		}

		public bool IsThumbsUp
		{
			get
			{
				return m_thumbsUp;
			}
		}

		public bool ButtonJoystick
		{
			get
			{
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					return OVRInput.Get(OVRInput.Button.PrimaryThumbstick, m_controllerType);
				}
				return false;
			}
		}

		public float GripTrigger
		{
			get
			{
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					return OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger, m_controllerType);
				}
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
				{
					SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
					if (viveControllerDevice != null)
					{
						return (!viveControllerDevice.GetPress(8589934592uL)) ? 0f : 1f;
					}
				}
				return 0f;
			}
		}

		public float IndexTrigger
		{
			get
			{
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					return OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, m_controllerType);
				}
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
				{
					SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
					if (viveControllerDevice != null)
					{
						return viveControllerDevice.GetAxis(EVRButtonId.k_EButton_Axis1).x;
					}
				}
				return 0f;
			}
		}

		public Vector3 GetLocalControllerVelocity
		{
			get
			{
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					return OVRInput.GetLocalControllerVelocity(m_controllerType);
				}
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
				{
					SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
					if (viveControllerDevice != null)
					{
						return viveControllerDevice.velocity;
					}
				}
				return Vector3.zero;
			}
		}

		public Vector3 GetWorldControllerVelocity
		{
			get
			{
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					return VR_Manager.TrackingRoot.transform.rotation * OVRInput.GetLocalControllerVelocity(m_controllerType);
				}
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
				{
					SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
					if (viveControllerDevice != null)
					{
						return VR_Manager.TrackingRoot.transform.rotation * viveControllerDevice.velocity;
					}
				}
				return Vector3.zero;
			}
		}

		public Vector3 GetLocalControllerPosition
		{
			get
			{
				if (TrackTrans != null)
				{
					return TrackTrans.localPosition;
				}
				Debug.LogError("ハンドトラッキングの位置参照できない");
				return Vector3.zero;
			}
		}

		public Vector3 GetPosition
		{
			get
			{
				if (TrackTrans != null)
				{
					return TrackTrans.position;
				}
				Debug.LogError("ハンドトラッキングの位置参照できない");
				return Vector3.zero;
			}
		}

		public static TrackedController GetController(Hand.HANDEDNESS handedness)
		{
			return m_cachedControllers[(int)handedness];
		}

		private void Awake()
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				m_controllerType = ((handedness == Hand.HANDEDNESS.L) ? OVRInput.Controller.LTouch : OVRInput.Controller.RTouch);
				TrackTrans = oculusTrackObj;
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_RenderModel componentInChildren = viveTrackObj.GetComponentInChildren<SteamVR_RenderModel>();
				componentInChildren.gameObject.SetActive(false);
				TrackTrans = viveTrackObj.transform;
			}
			int num = ((handedness != Hand.HANDEDNESS.L) ? 1 : 0);
			Debug.Assert(m_cachedControllers[num] == null, "Attempted to create multiple TrackedControllers for same hand. TrackedControllers should only be one per hand.");
			m_cachedControllers[num] = this;
		}

		private void Update()
		{
			CheckActive();
			Update_Vibration();
			Update_Swipe();
		}

		private void LateUpdate()
		{
			float time = Time.time;
			bool flag = !OVRInput.Get(OVRInput.NearTouch.PrimaryIndexTrigger, m_controllerType);
			if (flag)
			{
				m_lastPoint = time;
			}
			else
			{
				m_lastNonPoint = time;
			}
			bool flag2 = !OVRInput.Get(OVRInput.NearTouch.PrimaryThumbButtons, m_controllerType);
			if (flag2)
			{
				m_lastThumb = time;
			}
			else
			{
				m_lastNonThumb = time;
			}
			if (flag != IsPoint && ((flag && time - m_lastNonPoint > 0.05f) || (!flag && time - m_lastPoint > 0.05f)))
			{
				m_point = flag;
			}
			if (flag2 != IsThumbsUp && ((flag2 && time - m_lastNonThumb > 0.15f) || (!flag2 && time - m_lastThumb > 0.15f)))
			{
				m_thumbsUp = flag2;
			}
		}

		private void CheckActive()
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				IsActiveTracking = (OVRInput.GetActiveController() & m_controllerType) != 0;
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				IsActiveTracking = viveTrackObj.isValid;
			}
		}

		public static bool ViveButtonDown_All(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.L || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[0] != null)
			{
				flag |= m_cachedControllers[0].ViveButtonDown_One(button);
			}
			if ((handness == Hand.HANDEDNESS.R || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[1] != null)
			{
				flag |= m_cachedControllers[1].ViveButtonDown_One(button);
			}
			return flag;
		}

		public static bool ViveButtonDown_All(ulong buttonMask, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.L || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[0] != null)
			{
				flag |= m_cachedControllers[0].ViveButtonDown_One(buttonMask);
			}
			if ((handness == Hand.HANDEDNESS.R || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[1] != null)
			{
				flag |= m_cachedControllers[1].ViveButtonDown_One(buttonMask);
			}
			return flag;
		}

		public static bool ViveButtonDown_L(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.L || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[0] != null)
			{
				flag |= m_cachedControllers[0].ViveButtonDown_One(button);
			}
			return flag;
		}

		public static bool ViveButtonDown_R(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.R || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[1] != null)
			{
				flag |= m_cachedControllers[1].ViveButtonDown_One(button);
			}
			return flag;
		}

		private bool ViveButtonDown_One(EVRButtonId button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null)
				{
					if (ViveCheckIsDPad(button))
					{
						return ViveDPadDown_One(button);
					}
					return viveControllerDevice.GetPressDown(button);
				}
			}
			return false;
		}

		private bool ViveButtonDown_One(ulong button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null)
				{
					return viveControllerDevice.GetPressDown(button);
				}
			}
			return false;
		}

		public static bool ViveButton_All(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.L || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[0] != null)
			{
				flag |= m_cachedControllers[0].ViveButton_One(button);
			}
			if ((handness == Hand.HANDEDNESS.R || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[1] != null)
			{
				flag |= m_cachedControllers[1].ViveButton_One(button);
			}
			return flag;
		}

		public static bool ViveButton_L(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.L || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[0] != null)
			{
				flag |= m_cachedControllers[0].ViveButton_One(button);
			}
			return flag;
		}

		public static bool ViveButton_R(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.R || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[1] != null)
			{
				flag |= m_cachedControllers[1].ViveButton_One(button);
			}
			return flag;
		}

		public bool ViveButton_One(EVRButtonId button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null)
				{
					if (ViveCheckIsDPad(button))
					{
						return ViveDPad_One(button);
					}
					return viveControllerDevice.GetPress(button);
				}
			}
			return false;
		}

		public bool ViveButton_One(ulong buttonMask)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null)
				{
					return viveControllerDevice.GetPress(buttonMask);
				}
			}
			return false;
		}

		private bool ViveDPadDown_One(EVRButtonId button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null && viveControllerDevice.GetPressDown(EVRButtonId.k_EButton_Axis0) && ViveCheckDpadAxis(button, viveControllerDevice.GetAxis()))
				{
					return true;
				}
			}
			return false;
		}

		private bool ViveDPad_One(EVRButtonId button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null && viveControllerDevice.GetPress(EVRButtonId.k_EButton_Axis0) && ViveCheckDpadAxis(button, viveControllerDevice.GetAxis()))
				{
					return true;
				}
			}
			return false;
		}

		private static bool ButtonUp_AllVive(EVRButtonId button, Hand.HANDEDNESS handness = Hand.HANDEDNESS.NONE)
		{
			bool flag = false;
			if ((handness == Hand.HANDEDNESS.L || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[0] != null)
			{
				flag |= m_cachedControllers[0].ViveButtonUp_One(button);
			}
			if ((handness == Hand.HANDEDNESS.R || handness == Hand.HANDEDNESS.NONE) && m_cachedControllers[1] != null)
			{
				flag |= m_cachedControllers[1].ViveButtonUp_One(button);
			}
			return flag;
		}

		private bool ViveButtonUp_One(EVRButtonId button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null)
				{
					if (ViveCheckIsDPad(button))
					{
						return ViveDPadUp_One(button);
					}
					return viveControllerDevice.GetPressUp(button);
				}
			}
			return false;
		}

		private bool ViveDPadUp_One(EVRButtonId button)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				if (viveControllerDevice != null && viveControllerDevice.GetPressUp(EVRButtonId.k_EButton_Axis0) && ViveCheckDpadAxis(button, viveControllerDevice.GetAxis()))
				{
					return true;
				}
			}
			return false;
		}

		private static bool ViveCheckIsDPad(EVRButtonId button)
		{
			if (button == EVRButtonId.k_EButton_DPad_Left || button == EVRButtonId.k_EButton_DPad_Up || button == EVRButtonId.k_EButton_DPad_Right || button == EVRButtonId.k_EButton_DPad_Down)
			{
				return true;
			}
			return false;
		}

		private static bool ViveCheckDpadAxis(EVRButtonId button, Vector2 axis)
		{
			switch (button)
			{
			case EVRButtonId.k_EButton_DPad_Up:
				return axis.y > 0.5f;
			case EVRButtonId.k_EButton_DPad_Down:
				return axis.y < -0.5f;
			case EVRButtonId.k_EButton_DPad_Left:
				return axis.x < -0.5f;
			case EVRButtonId.k_EButton_DPad_Right:
				return axis.x > 0.5f;
			default:
				return false;
			}
		}

		public Vector2 SwipeMove()
		{
			return nowSwipeMove;
		}

		public SteamVR_Controller.Device GetViveControllerDevice()
		{
			if (viveTrackObj.index != SteamVR_TrackedObject.EIndex.None)
			{
				return SteamVR_Controller.Input((int)viveTrackObj.index);
			}
			return null;
		}

		public void Vibration(byte[] clip)
		{
			if (clip.Length == 0)
			{
				return;
			}
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				OVRHapticsClip clip2 = new OVRHapticsClip(clip, clip.Length);
				OVRHaptics.OVRHapticsChannel oVRHapticsChannel = ((handedness != Hand.HANDEDNESS.L) ? OVRHaptics.RightChannel : OVRHaptics.LeftChannel);
				oVRHapticsChannel.Preempt(clip2);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				viveVibData = new ushort[clip.Length];
				for (int i = 0; i < viveVibData.Length; i++)
				{
					float num = (float)(int)clip[i] / 255f;
					ushort num2 = (ushort)(num * 2000f);
					viveVibData[i] = num2;
				}
				viveVibTimer = 0f;
				SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
				viveControllerDevice.TriggerHapticPulse(viveVibData[0]);
			}
		}

		public void VibrationStop()
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				OVRHaptics.OVRHapticsChannel oVRHapticsChannel = ((handedness != Hand.HANDEDNESS.L) ? OVRHaptics.RightChannel : OVRHaptics.LeftChannel);
				oVRHapticsChannel.Clear();
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				viveVibData = null;
				viveVibTimer = 0f;
			}
		}

		private void Update_Vibration()
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR && viveVibData != null)
			{
				viveVibTimer += Time.deltaTime;
				int num = (int)(viveVibTimer * 320f);
				if (num < viveVibData.Length)
				{
					SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
					viveControllerDevice.TriggerHapticPulse(viveVibData[num]);
				}
				else
				{
					viveVibData = null;
				}
			}
		}

		private void Update_Swipe()
		{
			if (VR_Manager.Platform != VR_Manager.PLATFORM.OpenVR)
			{
				return;
			}
			foreach (Log2D swipeLog in swipeLogs)
			{
				swipeLog.Update();
			}
			swipeLogs.RemoveAll(SwipeLogTimeOut);
			bool flag = false;
			SteamVR_Controller.Device viveControllerDevice = GetViveControllerDevice();
			if (viveControllerDevice != null)
			{
				flag = viveControllerDevice.GetTouch(4294967296uL);
				if (flag)
				{
					if (!prevTouchPad)
					{
						swipeLogs.Clear();
					}
					Vector2 axis = viveControllerDevice.GetAxis();
					swipeLogs.Add(new Log2D(axis));
				}
			}
			prevTouchPad = flag;
			if (swipeLogs.Count >= 2)
			{
				nowSwipeMove = Vector2.zero;
				float num = 0f;
				for (int i = 1; i < swipeLogs.Count; i++)
				{
					Vector2 vector = swipeLogs[i].pos - swipeLogs[i - 1].pos;
					nowSwipeMove += vector;
					num += swipeLogs[i].time - swipeLogs[i - 1].time;
				}
				nowSwipeMove /= num;
				nowSwipeMove.y *= -1f;
				if (nowSwipeMove.magnitude < swipeMin)
				{
					nowSwipeMove = Vector2.zero;
				}
				if (nowSwipeMove.y != 0f)
				{
					MonoBehaviour.print("Swipe Y:" + nowSwipeMove.y);
				}
				nowSwipeMove *= swipeRate;
			}
		}

		private bool SwipeLogTimeOut(Log2D check)
		{
			return check.time >= swipeLogTime;
		}

		public static byte[] AudioClipToVibrationData(AudioClip audioClip, int channel = 0)
		{
			float[] array = new float[audioClip.samples * audioClip.channels];
			audioClip.GetData(array, 0);
			return InitializeFromAudioFloatTrack(array, audioClip.frequency, audioClip.channels, channel);
		}

		private static byte[] InitializeFromAudioFloatTrack(float[] sourceData, double sourceFrequency, int sourceChannelCount, int sourceChannel)
		{
			double num = sourceFrequency / 320.0;
			int num2 = (int)num;
			double num3 = num - (double)num2;
			double num4 = 0.0;
			int num5 = sourceData.Length;
			int num6 = 0;
			int num7 = num5 / sourceChannelCount / num2 + 1;
			byte[] array = new byte[num7];
			int num8 = sourceChannel % sourceChannelCount;
			while (num8 < num5 && num6 < num7)
			{
				array[num6] = (byte)(Mathf.Clamp01(Mathf.Abs(sourceData[num8])) * 255f);
				num8 += num2 * sourceChannelCount;
				num4 += num3;
				if ((int)num4 > 0)
				{
					num8 += (int)num4 * sourceChannelCount;
					num4 -= (double)(int)num4;
				}
				num6++;
			}
			return array;
		}
	}
}
