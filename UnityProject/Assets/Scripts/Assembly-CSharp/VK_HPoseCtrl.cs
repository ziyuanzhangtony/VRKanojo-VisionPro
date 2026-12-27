using System;
using System.Collections.Generic;
using UnityEngine;
using VRKanojoTouch;

public class VK_HPoseCtrl : MonoBehaviour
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

	private Dictionary<int, BodyGrabbable> poseTaregetDict_ = new Dictionary<int, BodyGrabbable>();

	private Dictionary<int, ManGrabbable> manTaregetDict_ = new Dictionary<int, ManGrabbable>();

	[SerializeField]
	private AnimationPoseInfo AnimPoseInfo = new AnimationPoseInfo();

	public void Init(CharFemale _female, CharMale _male, int _action, int _mode)
	{
		switch (_action)
		{
		case 2:
			LoadAnimationPoseInfo(_female, "houshi", _mode);
			LoadManPoseInfo(_male, "houshi", _mode);
			break;
		case 3:
			LoadAnimationPoseInfo(_female, "sonyu", _mode);
			LoadManPoseInfo(_male, "sonyu", _mode);
			break;
		}
	}

	public bool Proc(AnimatorStateInfo _ai, CharFemale _female, CharMale _male)
	{
		if (0 == 0)
		{
			TouchPrefabSetPosProc(_ai, _female, _male);
		}
		return true;
	}

	public void TouchPrefabSetPosProc(AnimatorStateInfo _ai, CharFemale _female, CharMale _male)
	{
	}

	private void LoadAnimationPoseInfo(CharFemale _female, string _loadFile, int _loadAnimID)
	{
		string text = GlobalMethod.LoadAllListText(ctrlFlag.strAssetListFolder, "AnimationPose_f_" + _loadFile);
		AnimPoseInfo = new AnimationPoseInfo();
		if (text == string.Empty)
		{
			return;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			if (_loadAnimID == i)
			{
				int num = 0;
				int.TryParse(data[i, num++], out AnimPoseInfo.id);
				AnimPoseInfo.assetpath = data[i, num++];
				AnimPoseInfo.fileName = data[i, num++];
				AnimPoseInfo.moveType = data[i, num++];
				AnimPoseInfo.reverse = data[i, num++];
				int.TryParse(data[i, num++], out AnimPoseInfo.max);
				AnimPoseInfo.PoseTrans_ = new Dictionary<int, AnimationPose>();
				for (int j = 0; j < AnimPoseInfo.max; j++)
				{
					AnimPoseInfo.PoseTrans_[j] = new AnimationPose();
					AnimPoseInfo.PoseTrans_[j].parentName = data[i, num++];
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].posX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].posY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].posZ);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].rotX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].rotY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].rotZ);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hposX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hposY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hposZ);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hrotX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hrotY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hrotZ);
				}
				break;
			}
		}
		if (0 >= AnimPoseInfo.max)
		{
			return;
		}
		GameObject gameObject = CommonLib.LoadAsset<GameObject>(AnimPoseInfo.assetpath, AnimPoseInfo.fileName, false, string.Empty);
		if (!(null != gameObject))
		{
			return;
		}
		for (int k = 0; k < AnimPoseInfo.max; k++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			if (_female.femaleBody.dictTransBone.ContainsKey(AnimPoseInfo.PoseTrans_[k].parentName))
			{
				gameObject2.transform.SetParent(_female.femaleBody.dictTransBone[AnimPoseInfo.PoseTrans_[k].parentName]);
			}
			gameObject2.transform.localPosition = new Vector3(AnimPoseInfo.PoseTrans_[k].posX, AnimPoseInfo.PoseTrans_[k].posY, AnimPoseInfo.PoseTrans_[k].posZ);
			gameObject2.transform.localEulerAngles = new Vector3(AnimPoseInfo.PoseTrans_[k].rotX, AnimPoseInfo.PoseTrans_[k].rotY, AnimPoseInfo.PoseTrans_[k].rotZ);
			poseTaregetDict_.Add(k, gameObject2.GetComponent<BodyGrabbable>());
			poseTaregetDict_[k].SetHandTrans(new Vector3(AnimPoseInfo.PoseTrans_[k].hposX, AnimPoseInfo.PoseTrans_[k].hposY, AnimPoseInfo.PoseTrans_[k].hposZ), new Vector3(AnimPoseInfo.PoseTrans_[k].hrotX, AnimPoseInfo.PoseTrans_[k].hrotY, AnimPoseInfo.PoseTrans_[k].hrotZ));
			poseTaregetDict_[k].moveType = AnimPoseInfo.moveType;
			poseTaregetDict_[k].reverse = AnimPoseInfo.reverse;
		}
		gameObject = null;
	}

	private void LoadManPoseInfo(CharMale _male, string _loadFile, int _loadAnimID)
	{
		string text = GlobalMethod.LoadAllListText(ctrlFlag.strAssetListFolder, "AnimationPose_m_" + _loadFile);
		AnimPoseInfo = new AnimationPoseInfo();
		if (text == string.Empty)
		{
			return;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			if (_loadAnimID == i)
			{
				int num = 0;
				int.TryParse(data[i, num++], out AnimPoseInfo.id);
				AnimPoseInfo.assetpath = data[i, num++];
				AnimPoseInfo.fileName = data[i, num++];
				AnimPoseInfo.moveType = data[i, num++];
				AnimPoseInfo.reverse = data[i, num++];
				int.TryParse(data[i, num++], out AnimPoseInfo.max);
				AnimPoseInfo.PoseTrans_ = new Dictionary<int, AnimationPose>();
				for (int j = 0; j < AnimPoseInfo.max; j++)
				{
					AnimPoseInfo.PoseTrans_[j] = new AnimationPose();
					AnimPoseInfo.PoseTrans_[j].parentName = data[i, num++];
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].posX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].posY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].posZ);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].rotX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].rotY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].rotZ);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hposX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hposY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hposZ);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hrotX);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hrotY);
					float.TryParse(data[i, num++], out AnimPoseInfo.PoseTrans_[j].hrotZ);
				}
				break;
			}
		}
		if (0 >= AnimPoseInfo.max)
		{
			return;
		}
		GameObject gameObject = CommonLib.LoadAsset<GameObject>(AnimPoseInfo.assetpath, AnimPoseInfo.fileName, false, string.Empty);
		if (!(null != gameObject))
		{
			return;
		}
		for (int k = 0; k < AnimPoseInfo.max; k++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			if (_male.maleBody.dictTransBone.ContainsKey(AnimPoseInfo.PoseTrans_[k].parentName))
			{
				gameObject2.transform.SetParent(_male.maleBody.dictTransBone[AnimPoseInfo.PoseTrans_[k].parentName]);
			}
			gameObject2.transform.localPosition = new Vector3(AnimPoseInfo.PoseTrans_[k].posX, AnimPoseInfo.PoseTrans_[k].posY, AnimPoseInfo.PoseTrans_[k].posZ);
			gameObject2.transform.localEulerAngles = new Vector3(AnimPoseInfo.PoseTrans_[k].rotX, AnimPoseInfo.PoseTrans_[k].rotY, AnimPoseInfo.PoseTrans_[k].rotZ);
			manTaregetDict_.Add(k, gameObject2.GetComponent<ManGrabbable>());
			manTaregetDict_[k].SetHandTrans(new Vector3(AnimPoseInfo.PoseTrans_[k].hposX, AnimPoseInfo.PoseTrans_[k].hposY, AnimPoseInfo.PoseTrans_[k].hposZ), new Vector3(AnimPoseInfo.PoseTrans_[k].hrotX, AnimPoseInfo.PoseTrans_[k].hrotY, AnimPoseInfo.PoseTrans_[k].hrotZ));
			manTaregetDict_[k].moveType = AnimPoseInfo.moveType;
			manTaregetDict_[k].reverse = AnimPoseInfo.reverse;
		}
		gameObject = null;
	}
}
