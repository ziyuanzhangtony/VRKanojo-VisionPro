using System;
using System.Collections.Generic;
using UnityEngine;

public class VK_HFaceCtrl : MonoBehaviour
{
	public class AnimationPose
	{
		public string parentName;

		public float posX;

		public float posY;

		public float posZ;

		public float rotX;

		public float rotY;

		public float rotZ;

		public float hposX;

		public float hposY;

		public float hposZ;

		public float hrotX;

		public float hrotY;

		public float hrotZ;
	}

	[Serializable]
	public class AnimationPoseInfo
	{
		public int id;

		public string assetpath;

		public string fileName;

		public string moveType;

		public string reverse;

		public int max;

		public Dictionary<int, AnimationPose> PoseTrans_;
	}

	public VK_HSceneFlagCtrl ctrlFlag;

	public AnimeLipSync lipSync;

	[SerializeField]
	private AnimationPoseInfo AnimPoseInfo = new AnimationPoseInfo();

	private Animator faceAnimator;

	public void Init(CharFemale _female, int _action, int _mode, string _pathAssetFolder = null)
	{
		switch (_action)
		{
		case 2:
			LoadFaceAnimationInfo(_female, "houshi", _mode);
			break;
		case 3:
			LoadFaceAnimationInfo(_female, "sonyu", _mode);
			break;
		}
	}

	public bool Proc(AnimatorStateInfo _ai, CharFemale _female, VK_HVoiceCtrl.VoiceKind state_)
	{
		if (0 == 0)
		{
			switch (state_)
			{
			case VK_HVoiceCtrl.VoiceKind.breath:
				lipSync.enabled = true;
				lipSync.audio = _female.chaBody.asVoice;
				break;
			case VK_HVoiceCtrl.VoiceKind.voice:
				lipSync.enabled = false;
				lipSync.AgoTrans_.localEulerAngles = Vector3.zero;
				break;
			}
		}
		return true;
	}

	private void LoadFaceAnimationInfo(CharFemale _female, string _loadFile, int _loadAnimID, string _pathAssetFolder = null)
	{
		string assetBundleName = "animator/female/face/00.unity3d";
		string assetName = "vk_" + _loadFile + "_00_" + _loadAnimID.ToString("000") + "_00_face";
		if (_loadFile == "sonyu" && _loadAnimID == 3)
		{
			assetBundleName = "animator/female/face/01.unity3d";
		}
		if (_loadFile == "houshi" && _loadAnimID == 2)
		{
			assetBundleName = "animator/female/face/01.unity3d";
		}
		_female.chaBody.LoadFaceAnimation(assetBundleName, assetName);
		faceAnimator = _female.animFace;
		lipSync.animator = faceAnimator;
		lipSync.AgoTrans_ = _female.animFace.transform.FindChild("N_head").FindChild("J_face_core").FindChild("DontMove");
	}
}
