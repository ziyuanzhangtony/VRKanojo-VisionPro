using UnityEngine;

namespace VRKanojo
{
	public class GlobalVRKanojo
	{
		public static int _MenuStatus;

		public static GameObject _MenuCurrentOBJ;

		public static int GameVersion_ = 100;

		public static bool InitSetUpFlag_;

		public static bool SetQualityFlag_;

		public static bool UpdateEffectEnable_;

		public static bool IsFemalePrefabMocapData_;

		public static bool IsThirdPerson_;

		public static int SelectHNo_;

		public static int SelectHCategory_;

		public static float poseValue_;

		public static float disableGrabItemCount_;

		public static bool isBeFan_;

		public static bool nipTouchFlag_;

		public static float nipTouchCount_;

		public static float nipTouchLimit_;

		public static bool GazePointer_;

		public static bool Reticle_;

		public static bool ForceMouse_;

		public static bool GomuSonFlag_;

		public static bool FromMainScenario_;

		public static int SelectedPageNow_;

		public static bool phoneCameraFlag_;

		public static bool isDoFan_;

		public static string m_grabbedObjName_ = string.Empty;

		public static int handPoseId;

		public static bool phoneFlagFromCommand_;

		public static int ItemGrabbableType_;

		public static bool NightMapFlag_;

		public static int iSelectedMap_ = -1;

		public static float fInteractiveGamePt;

		public static bool isSceneDebug_ = true;

		public static bool isOmakeModePlay_;

		public static bool isEnableSexMode;
	}
}
