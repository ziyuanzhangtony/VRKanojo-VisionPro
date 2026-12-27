using UnityEngine;
using VRKanojo;
using VRKanojoTouch;
using Valve.VR;

namespace Manager
{
	public static class VK_Input
	{
		private const int INPUTFLAG_ON = 1;

		private const int INPUTFLAG_OFF = 0;

		private const int INPUTFLAG_CHANGE = 2;

		private const int INPUTMASK_SWITCH = 1;

		private const int INPUTSTATE_NONE = 0;

		private const int INPUTSTATE_DOWN = 3;

		private const int INPUTSTATE_HOLD = 1;

		private const int INPUTSTATE_UP = 2;

		private const string XBOX360_Back = "Back";

		private const string XBOX360_Start = "Start";

		private const string XBOX360_AButton = "AButton";

		private const string XBOX360_BButton = "BButton";

		private const string XBOX360_XButton = "XButton";

		private const string XBOX360_YButton = "YButton";

		private const string XBOX360_L3Button = "L3Button";

		private const string XBOX360_R3Button = "R3Button";

		private const string XBOX360_LButton = "LButton";

		private const string XBOX360_RButton = "RButton";

		private const string XBOX360_LStickX = "LStickX";

		private const string XBOX360_LStickY = "LStickY";

		private const string XBOX360_RStickX = "RStickX";

		private const string XBOX360_RStickY = "RStickY";

		private const string XBOX360_LTrigger = "LTrigger";

		private const string XBOX360_RTrigger = "RTrigger";

		private const OVRInput.Controller OVRController_TouchGamepad = OVRInput.Controller.Touch | OVRInput.Controller.Gamepad;

		private const float RECENTER_TIME = 1f;

		private static float menuHold;

		private static bool recenterd;

		private static int decision;

		public static bool DecisionDown
		{
			get
			{
				return decision == 3;
			}
		}

		public static bool DecisionUp
		{
			get
			{
				return decision == 2;
			}
		}

		public static bool MenuButtonDown { get; private set; }

		public static bool RecenterButtonDown { get; private set; }

		public static bool RecenterMenuButton { get; set; }

		public static void Update()
		{
			UpdateState(ref decision, CheckDecision());
			Update_Menu_Recenter();
		}

		private static void UpdateState(ref int state, bool flag)
		{
			bool flag2 = (state & 1) != 0;
			state = (flag ? 1 : 0);
			if (flag != flag2)
			{
				state |= 2;
			}
		}

		private static bool CheckDecision()
		{
			bool flag = false;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.Get(OVRInput.RawButton.A, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.Get(OVRInput.RawButton.X, OVRInput.Controller.Touch);
				flag |= OVRInput.Get(OVRInput.Button.One, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButton_All(EVRButtonId.k_EButton_Axis0);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButton("AButton");
			}
			return flag | Input.GetMouseButton(0);
		}

		private static void Update_Menu_Recenter()
		{
			MenuButtonDown = false;
			RecenterButtonDown = false;
			bool flag = false;
			if (CheckMenu_Button())
			{
				MenuButtonDown = true;
				flag = true;
			}
			if (CheckMenu_Recenter())
			{
				RecenterButtonDown = true;
				flag = true;
			}
			if (flag)
			{
				recenterd = false;
				menuHold = 0f;
			}
			if (CheckMenu_Hold())
			{
				menuHold += Time.deltaTime;
				if (menuHold >= 1f)
				{
					RecenterButtonDown = true;
					recenterd = true;
					menuHold = 0f;
				}
			}
			else if (menuHold > 0f)
			{
				if (!recenterd)
				{
					MenuButtonDown = true;
				}
				recenterd = false;
				menuHold = 0f;
			}
		}

		private static bool CheckMenu_Hold()
		{
			bool flag = false;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.Get(OVRInput.RawButton.Start, OVRInput.Controller.Touch);
				flag |= OVRInput.Get(OVRInput.Button.Back, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButton_All(EVRButtonId.k_EButton_ApplicationMenu);
			}
			return flag;
		}

		private static bool CheckMenu_Button()
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				return OVRInput.GetDown(OVRInput.RawButton.Start, OVRInput.Controller.Gamepad);
			}
			return Input.GetButtonDown("Start");
		}

		private static bool CheckMenu_Recenter()
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				return OVRInput.GetDown(OVRInput.RawButton.Back, OVRInput.Controller.Gamepad) | RecenterMenuButton;
			}
			return Input.GetButtonDown("Back") | RecenterMenuButton;
		}

		public static bool H_ActStart()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(0);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.A, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.X, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(EVRButtonId.k_EButton_DPad_Up);
			}
			if (VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("AButton");
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static bool H_ActEnd()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(1);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.B, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.Y, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(EVRButtonId.k_EButton_DPad_Up);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("BButton");
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static bool H_ChangeNext()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(2);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.LThumbstickRight, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.RThumbstickRight, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.DpadRight, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(EVRButtonId.k_EButton_DPad_Right);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("YButton");
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static bool H_ChangePrev()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(0);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.LThumbstickLeft, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.RThumbstickLeft, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.DpadLeft, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(EVRButtonId.k_EButton_DPad_Left);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("XButton");
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static float H_SpeedChange(float multiplier)
		{
			float num = multiplier * 4f;
			float num2 = multiplier * 0.25f;
			float num3 = 0f;
			num3 += Input.GetAxis("Mouse ScrollWheel") * num;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				num3 += OVRInput.Get(OVRInput.RawAxis2D.LThumbstick, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad).y * num2;
				num3 += OVRInput.Get(OVRInput.RawAxis2D.RThumbstick, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad).y * num2;
				if (OVRInput.Get(OVRInput.RawButton.DpadUp, OVRInput.Controller.Remote))
				{
					num3 += num2;
				}
				else if (OVRInput.Get(OVRInput.RawButton.DpadDown, OVRInput.Controller.Remote))
				{
					num3 -= num2;
				}
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				if (TrackedController.ViveButton_All(EVRButtonId.k_EButton_DPad_Up))
				{
					num3 += num2;
				}
				if (TrackedController.ViveButton_All(EVRButtonId.k_EButton_DPad_Down))
				{
					num3 -= num2;
				}
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				num3 += Input.GetAxis("LStickY") * num2;
				num3 += Input.GetAxis("RStickY") * num2;
			}
			if (CancelOnMenu())
			{
				num3 = 0f;
			}
			return num3;
		}

		public static bool H_OutEjaculation()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(1);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.B, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.Y, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.DpadRight, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(EVRButtonId.k_EButton_DPad_Right);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("BButton");
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static bool H_InEjaculation()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(0);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.A, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.X, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.DpadLeft, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(EVRButtonId.k_EButton_DPad_Left);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("AButton");
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static float H_FreeEjaculation()
		{
			float num = 0f;
			if (Input.GetMouseButton(0))
			{
				num += 0.5f;
			}
			TrackedController controller = TrackedController.GetController(Hand.HANDEDNESS.L);
			TrackedController controller2 = TrackedController.GetController(Hand.HANDEDNESS.R);
			num += ((!(controller != null)) ? 0f : controller.IndexTrigger);
			num += ((!(controller2 != null)) ? 0f : controller2.IndexTrigger);
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				num += Input.GetAxis("LTrigger");
				num += Input.GetAxis("RTrigger");
			}
			return Mathf.Clamp01(num);
		}

		public static bool H_EndFreeEjaculation()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(1);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.B, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.RawButton.Y, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.Remote);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_All(4294967296uL);
			}
			if (Config.IntputData.UseXInputControl != 0 && VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				flag |= Input.GetButtonDown("BButton");
			}
			return flag;
		}

		public static int CaressTechnique(Hand.HANDEDNESS handedness)
		{
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				if ((handedness == Hand.HANDEDNESS.R && OVRInput.Get(OVRInput.RawButton.RIndexTrigger, OVRInput.Controller.Touch)) || (handedness == Hand.HANDEDNESS.L && OVRInput.Get(OVRInput.RawButton.LIndexTrigger, OVRInput.Controller.Touch)))
				{
					return 1;
				}
				if ((handedness == Hand.HANDEDNESS.R && OVRInput.Get(OVRInput.RawButton.A, OVRInput.Controller.Touch)) || (handedness == Hand.HANDEDNESS.L && OVRInput.Get(OVRInput.RawButton.X, OVRInput.Controller.Touch)))
				{
					return 2;
				}
				if ((handedness == Hand.HANDEDNESS.R && OVRInput.Get(OVRInput.RawButton.B, OVRInput.Controller.Touch)) || (handedness == Hand.HANDEDNESS.L && OVRInput.Get(OVRInput.RawButton.Y, OVRInput.Controller.Touch)))
				{
					return 3;
				}
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				TrackedController controller = TrackedController.GetController(handedness);
				if (controller == null)
				{
					return 0;
				}
				if (controller.ViveButton_One(4uL))
				{
					return 1;
				}
				if (controller.ViveButton_One(EVRButtonId.k_EButton_DPad_Left))
				{
					return 2;
				}
				if (controller.ViveButton_One(EVRButtonId.k_EButton_DPad_Right))
				{
					return 3;
				}
			}
			return 0;
		}

		public static bool GazeTouchIn_L()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(0);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.LThumbstick, OVRInput.Controller.Gamepad);
			}
			else if (Config.IntputData.UseXInputControl != 0)
			{
				flag |= Input.GetButtonDown("L3Button");
			}
			return flag;
		}

		public static bool GazeTouchOut_L()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(0);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.LThumbstick, OVRInput.Controller.Gamepad);
			}
			else if (Config.IntputData.UseXInputControl != 0)
			{
				flag |= Input.GetButtonDown("L3Button");
			}
			return flag;
		}

		public static bool GazeTouchIn_R()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(1);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.RThumbstick, OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.Remote);
			}
			else if (Config.IntputData.UseXInputControl != 0)
			{
				flag |= Input.GetButtonDown("R3Button");
			}
			return flag;
		}

		public static bool GazeTouchOut_R()
		{
			bool flag = false;
			flag |= Input.GetMouseButtonDown(1);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.RThumbstick, OVRInput.Controller.Gamepad);
				flag |= OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.Remote);
			}
			else if (Config.IntputData.UseXInputControl != 0)
			{
				flag |= Input.GetButtonDown("R3Button");
			}
			return flag;
		}

		public static Vector2 GazeTouchMove_L()
		{
			float num = 0.5f;
			float num2 = 2f;
			Vector2 zero = Vector2.zero;
			zero.x += Input.GetAxis("Mouse X") * num;
			zero.y += Input.GetAxis("Mouse Y") * num;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				zero += OVRInput.Get(OVRInput.RawAxis2D.LThumbstick, OVRInput.Controller.Gamepad);
				if (OVRInput.Get(OVRInput.Button.DpadLeft, OVRInput.Controller.Remote))
				{
					zero.x -= num2 * Time.deltaTime;
				}
				if (OVRInput.Get(OVRInput.Button.DpadRight, OVRInput.Controller.Remote))
				{
					zero.x += num2 * Time.deltaTime;
				}
				if (OVRInput.Get(OVRInput.Button.DpadUp, OVRInput.Controller.Remote))
				{
					zero.y += num2 * Time.deltaTime;
				}
				if (OVRInput.Get(OVRInput.Button.DpadDown, OVRInput.Controller.Remote))
				{
					zero.y -= num2 * Time.deltaTime;
				}
			}
			else if (Config.IntputData.UseXInputControl != 0)
			{
				zero.x += Input.GetAxis("LStickX");
				zero.y += Input.GetAxis("LStickY");
			}
			return zero;
		}

		public static Vector2 GazeTouchMove_R()
		{
			float num = 0.5f;
			float num2 = 50f;
			Vector2 zero = Vector2.zero;
			zero.x += Input.GetAxis("Mouse X") * num;
			zero.y += Input.GetAxis("Mouse Y") * num;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				zero += OVRInput.Get(OVRInput.RawAxis2D.RThumbstick, OVRInput.Controller.Gamepad);
				if (OVRInput.Get(OVRInput.Button.DpadLeft, OVRInput.Controller.Remote))
				{
					zero.x -= num2 * Time.deltaTime;
				}
				if (OVRInput.Get(OVRInput.Button.DpadRight, OVRInput.Controller.Remote))
				{
					zero.x += num2 * Time.deltaTime;
				}
				if (OVRInput.Get(OVRInput.Button.DpadUp, OVRInput.Controller.Remote))
				{
					zero.y += num2 * Time.deltaTime;
				}
				if (OVRInput.Get(OVRInput.Button.DpadDown, OVRInput.Controller.Remote))
				{
					zero.y -= num2 * Time.deltaTime;
				}
			}
			else if (Config.IntputData.UseXInputControl != 0)
			{
				zero.x += Input.GetAxis("RStickX");
				zero.y += Input.GetAxis("RStickY");
			}
			return zero;
		}

		public static bool GetRightTrigger()
		{
			bool flag = false;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.Get(OVRInput.RawButton.RIndexTrigger, OVRInput.Controller.Touch);
			}
			else if (VR_Manager.Platform != VR_Manager.PLATFORM.OpenVR)
			{
			}
			if (VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
			}
			if (CancelOnMenu())
			{
				flag = false;
			}
			return flag;
		}

		public static bool OnOffPhone()
		{
			bool flag = false;
			if (!Singleton<Game>.Instance.isEnding)
			{
				return false;
			}
			if (GlobalVRKanojo.phoneFlagFromCommand_)
			{
				GlobalVRKanojo.phoneFlagFromCommand_ = false;
				flag = true;
			}
			flag |= Input.GetMouseButtonDown(2);
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger, OVRInput.Controller.Touch);
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				flag |= TrackedController.ViveButtonDown_R(EVRButtonId.k_EButton_Grip);
			}
			return flag | Input.GetButtonDown("RButton");
		}

		public static float PhoneCameraScaleChange(float multiplier)
		{
			float num = multiplier * 4f;
			float num2 = multiplier * 0.25f;
			float num3 = 0f;
			num3 += Input.GetAxis("Mouse ScrollWheel") * num;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				num3 += OVRInput.Get(OVRInput.RawAxis2D.RThumbstick, OVRInput.Controller.Touch | OVRInput.Controller.Gamepad).y * num2;
				if (OVRInput.Get(OVRInput.RawButton.DpadUp, OVRInput.Controller.Remote))
				{
					num3 += num2;
				}
				else if (OVRInput.Get(OVRInput.RawButton.DpadDown, OVRInput.Controller.Remote))
				{
					num3 -= num2;
				}
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
			{
				if (TrackedController.ViveButton_R(EVRButtonId.k_EButton_DPad_Up))
				{
					num3 += num2;
				}
				if (TrackedController.ViveButton_R(EVRButtonId.k_EButton_DPad_Down))
				{
					num3 -= num2;
				}
			}
			if (Config.IntputData.UseXInputControl != 0)
			{
				num3 += Input.GetAxis("RStickY") * num2;
			}
			return num3;
		}

		public static void ChangeCameraRigMoveType()
		{
			bool flag = false;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				if (OVRInput.GetDown(OVRInput.RawButton.LIndexTrigger, OVRInput.Controller.LTouch))
				{
					flag = true;
				}
			}
			else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR && TrackedController.ViveButtonDown_L(EVRButtonId.k_EButton_Grip))
			{
				flag = true;
			}
			if (Input.GetButtonDown("LButton"))
			{
				flag = true;
			}
			if (flag)
			{
				Config.IntputData.CameraRigMoveType_ = (byte)((Config.IntputData.CameraRigMoveType_ + 1) % 2);
				if (Singleton<Scene>.IsInstance())
				{
					Singleton<Scene>.Instance.VRKanojoCommandControl_.inspectorOBJ_.NodeInput_.SetCameraRigMoveType();
				}
			}
		}

		public static Vector3 PosMove_L()
		{
			Vector3 zero = Vector3.zero;
			if (Config.IntputData.CameraRigMoveType_ != 0)
			{
				float num = 10f * Config.IntputData.cameraMoveAmount;
				float num2 = 0.01f * Config.IntputData.cameraMoveAmount;
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					if (OVRInput.GetDown(OVRInput.RawButton.LThumbstickLeft, OVRInput.Controller.LTouch))
					{
						zero.x -= num * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.RawButton.LThumbstickRight, OVRInput.Controller.LTouch))
					{
						zero.x += num * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.RawButton.LThumbstickUp, OVRInput.Controller.LTouch))
					{
						zero.z += num * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.RawButton.LThumbstickDown, OVRInput.Controller.LTouch))
					{
						zero.z -= num * Time.deltaTime;
					}
					if (OVRInput.Get(OVRInput.Button.DpadLeft, OVRInput.Controller.Remote))
					{
						zero.x -= num * Time.deltaTime;
					}
					if (OVRInput.Get(OVRInput.Button.DpadRight, OVRInput.Controller.Remote))
					{
						zero.x += num * Time.deltaTime;
					}
					if (OVRInput.Get(OVRInput.Button.DpadUp, OVRInput.Controller.Remote))
					{
						zero.z += num * Time.deltaTime;
					}
					if (OVRInput.Get(OVRInput.Button.DpadDown, OVRInput.Controller.Remote))
					{
						zero.z -= num * Time.deltaTime;
					}
				}
				else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
				{
					if (TrackedController.ViveButtonDown_L(EVRButtonId.k_EButton_DPad_Left))
					{
						zero.x -= num * Time.deltaTime;
					}
					if (TrackedController.ViveButtonDown_L(EVRButtonId.k_EButton_DPad_Right))
					{
						zero.x += num * Time.deltaTime;
					}
					if (TrackedController.ViveButtonDown_L(EVRButtonId.k_EButton_DPad_Up))
					{
						zero.z += num * Time.deltaTime;
					}
					if (TrackedController.ViveButtonDown_L(EVRButtonId.k_EButton_DPad_Down))
					{
						zero.z -= num * Time.deltaTime;
					}
				}
				if (Config.IntputData.UseXInputControl != 0)
				{
					zero.x += Input.GetAxis("LStickX") * num2;
					zero.z += Input.GetAxis("LStickY") * num2;
				}
			}
			return zero;
		}

		public static Vector3 RotYPosYMove_R()
		{
			Vector3 zero = Vector3.zero;
			if (Config.IntputData.CameraRigMoveType_ != 0)
			{
				float num = 10f * Config.IntputData.cameraMoveAmount;
				float num2 = 360f * Config.IntputData.cameraMoveAmount;
				float num3 = 0.01f * Config.IntputData.cameraMoveAmount;
				float num4 = 1f * Config.IntputData.cameraMoveAmount;
				if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
				{
					if (OVRInput.GetDown(OVRInput.RawButton.RThumbstickUp, OVRInput.Controller.RTouch))
					{
						zero.x += num * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.RawButton.RThumbstickDown, OVRInput.Controller.RTouch))
					{
						zero.x -= num * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.RawButton.RThumbstickLeft, OVRInput.Controller.RTouch))
					{
						zero.y -= num2 * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.RawButton.RThumbstickRight, OVRInput.Controller.RTouch))
					{
						zero.y += num2 * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.Button.DpadUp, OVRInput.Controller.Remote))
					{
						zero.x += num2 * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.Button.DpadDown, OVRInput.Controller.Remote))
					{
						zero.x -= num2 * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.Button.DpadLeft, OVRInput.Controller.Remote))
					{
						zero.y -= num * Time.deltaTime;
					}
					if (OVRInput.GetDown(OVRInput.Button.DpadRight, OVRInput.Controller.Remote))
					{
						zero.y += num * Time.deltaTime;
					}
				}
				else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
				{
					if (TrackedController.ViveButtonDown_R(EVRButtonId.k_EButton_DPad_Up))
					{
						zero.x += num * Time.deltaTime;
					}
					if (TrackedController.ViveButtonDown_R(EVRButtonId.k_EButton_DPad_Down))
					{
						zero.x -= num * Time.deltaTime;
					}
					if (TrackedController.ViveButtonDown_R(EVRButtonId.k_EButton_DPad_Left))
					{
						zero.y -= num2 * Time.deltaTime;
					}
					if (TrackedController.ViveButtonDown_R(EVRButtonId.k_EButton_DPad_Right))
					{
						zero.y += num2 * Time.deltaTime;
					}
				}
				if (Config.IntputData.UseXInputControl != 0)
				{
					zero.x += Input.GetAxis("RStickY") * num3;
					zero.y += Input.GetAxis("RStickX") * num4;
				}
			}
			return zero;
		}

		public static bool GetRightHandTrigger()
		{
			bool flag = false;
			if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
			{
				flag |= OVRInput.Get(OVRInput.RawButton.RHandTrigger, OVRInput.Controller.Touch);
			}
			else if (VR_Manager.Platform != VR_Manager.PLATFORM.OpenVR)
			{
			}
			if (VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
			}
			return flag;
		}

		private static bool CancelOnMenu()
		{
			if (null != OVRInspector.instance && OVRInspector.instance.IsMenuActive())
			{
				return true;
			}
			return false;
		}
	}
}
