using System;
using System.Collections.Generic;
using UnityEngine;

public class VK_YureCtrl : MonoBehaviour
{
	[Serializable]
	public class LayerInfo
	{
		public int layer;

		public float weight;
	}

	[Serializable]
	public class BreastShapeInfo
	{
		public bool breast = true;

		public bool nip = true;

		public void MemberInit()
		{
			breast = true;
			nip = true;
		}
	}

	[Serializable]
	public class Info
	{
		public string nameAnimation = string.Empty;

		public bool[] aIsActive = new bool[4];

		public BreastShapeInfo[] aBreastShape = new BreastShapeInfo[2];

		public List<LayerInfo> lstLayer = new List<LayerInfo>();
	}

	public List<Info> lstInfo = new List<Info>();

	public VK_HSceneFlagCtrl ctrlFlag;

	[Tooltip("動いているかの確認用")]
	public bool[] aIsActive = new bool[4] { true, true, true, true };

	[Tooltip("動いているかの確認用")]
	public BreastShapeInfo[] aBreastShape = new BreastShapeInfo[2];

	[SerializeField]
	private CharFemale chaFemale;

	[SerializeField]
	private CharMale chaMale;

	private BreastShapeInfo[] aBreastShapeEnable = new BreastShapeInfo[2];

	private void Start()
	{
		for (int i = 0; i < 2; i++)
		{
			aBreastShape[i] = new BreastShapeInfo();
			aBreastShapeEnable[i] = new BreastShapeInfo();
			aBreastShapeEnable[i].MemberInit();
		}
	}

	private void LateUpdate()
	{
		if ((bool)chaFemale)
		{
			Proc(chaFemale.getAnimatorStateInfo(0), chaFemale);
		}
	}

	public void Init(CharMale _male, CharFemale _female)
	{
		chaFemale = _female;
		chaMale = _male;
	}

	public bool LoadText(string _assetpath, string _file)
	{
		lstInfo.Clear();
		for (int i = 0; i < aIsActive.Length; i++)
		{
			aIsActive[i] = true;
		}
		for (int j = 0; j < 2; j++)
		{
			aBreastShape[j].MemberInit();
		}
		if ((bool)chaFemale)
		{
			chaFemale.playYure(0, true);
			chaFemale.playYure(1, true);
		}
		if (_file == string.Empty)
		{
			return false;
		}
		TextAsset textAsset = GlobalMethod.LoadAllFolderInOneFile<TextAsset>(_assetpath, _file);
		if (textAsset == null || textAsset.text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(textAsset.text, out data);
		int length = data.GetLength(0);
		for (int k = 0; k < length; k++)
		{
			Info info = new Info();
			info.nameAnimation = data[k, 0];
			info.aIsActive[0] = data[k, 1] == "1";
			info.aBreastShape[0] = new BreastShapeInfo();
			info.aBreastShape[0].breast = data[k, 2] == "1";
			info.aBreastShape[0].nip = data[k, 3] == "1";
			info.aIsActive[1] = data[k, 4] == "1";
			info.aBreastShape[1] = new BreastShapeInfo();
			info.aBreastShape[1].breast = data[k, 5] == "1";
			info.aBreastShape[1].nip = data[k, 6] == "1";
			info.aIsActive[2] = data[k, 7] == "1";
			info.aIsActive[3] = data[k, 8] == "1";
			string text = data[k, 9];
			if (text != string.Empty)
			{
				string[] array = text.Split(',');
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					LayerInfo layerInfo = new LayerInfo();
					string[] array3 = text2.Split('/');
					layerInfo.layer = int.Parse(array3[0]);
					layerInfo.weight = float.Parse(array3[1]);
					info.lstLayer.Add(layerInfo);
				}
			}
			lstInfo.Add(info);
		}
		return true;
	}

	private bool Proc(AnimatorStateInfo _ai, CharFemale _female)
	{
		if (chaFemale == null)
		{
			return false;
		}
		for (int i = 0; i < lstInfo.Count; i++)
		{
			Info info = lstInfo[i];
			if (!_female.nowMotionName.Equals(info.nameAnimation))
			{
				continue;
			}
			Active(info.aIsActive);
			Shape(info.aBreastShape);
			for (int j = 0; j < info.lstLayer.Count; j++)
			{
				LayerInfo layerInfo = info.lstLayer[j];
				if (!ctrlFlag.lstSyncAnimLayer.Contains(layerInfo.layer))
				{
					if (layerInfo.weight != chaFemale.getLayerWeight(layerInfo.layer))
					{
						chaFemale.setLayerWeight(layerInfo.weight, layerInfo.layer);
						if ((bool)chaMale && chaMale.animBody.layerCount > layerInfo.layer)
						{
							chaMale.setLayerWeight(layerInfo.weight, layerInfo.layer);
						}
						ctrlFlag.lstSyncAnimLayer.Add(layerInfo.layer);
					}
				}
				else if (layerInfo.weight == 0f)
				{
					chaFemale.setLayerWeight(layerInfo.weight, layerInfo.layer);
					if ((bool)chaMale && chaMale.animBody.layerCount > layerInfo.layer)
					{
						chaMale.setLayerWeight(layerInfo.weight, layerInfo.layer);
					}
					ctrlFlag.lstSyncAnimLayer.Remove(layerInfo.layer);
				}
			}
			return true;
		}
		if (ctrlFlag.lstSyncAnimLayer.Count != 0)
		{
			for (int k = 1; k < chaFemale.animBody.layerCount; k++)
			{
				chaFemale.setLayerWeight(0f, k);
			}
			if ((bool)chaMale)
			{
				for (int l = 1; l < chaMale.animBody.layerCount; l++)
				{
					chaMale.setLayerWeight(0f, l);
				}
			}
			ctrlFlag.lstSyncAnimLayer.Clear();
		}
		return false;
	}

	private void Active(bool[] _aIsActive)
	{
		for (int i = 0; i < aIsActive.Length; i++)
		{
			if (aIsActive[i] != _aIsActive[i])
			{
				chaFemale.playYure((CharFemaleBody.DynamicBoneKind)i, _aIsActive[i]);
				aIsActive[i] = _aIsActive[i];
			}
		}
	}

	private void Shape(BreastShapeInfo[] _shapeInfo)
	{
		for (int i = 0; i < 2; i++)
		{
			BreastShapeInfo breastShapeInfo = _shapeInfo[i];
			BreastShapeInfo breastShapeInfo2 = aBreastShape[i];
			if (breastShapeInfo.breast != breastShapeInfo2.breast)
			{
				if (breastShapeInfo.breast)
				{
					chaFemale.femaleCustom.EnableShapeBust((i != 0) ? 1 : 0);
				}
				else
				{
					chaFemale.femaleCustom.DisableShapeBust((i != 0) ? 1 : 0);
				}
				breastShapeInfo2.breast = breastShapeInfo.breast;
			}
			if (breastShapeInfo.nip != breastShapeInfo2.nip)
			{
				if (breastShapeInfo.nip)
				{
					chaFemale.femaleCustom.EnableShapeNip((i != 0) ? 1 : 0);
				}
				else
				{
					chaFemale.femaleCustom.DisableShapeNip((i != 0) ? 1 : 0);
				}
				breastShapeInfo2.nip = breastShapeInfo.nip;
			}
		}
	}
}
