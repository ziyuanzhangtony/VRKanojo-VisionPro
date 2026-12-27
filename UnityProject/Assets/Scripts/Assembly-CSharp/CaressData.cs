using System.Collections.Generic;
using System.Xml;
using ASA;
using RootMotion.FinalIK;
using UnityEngine;

internal class CaressData
{
	private enum CHARA
	{
		FEMALE = 0,
		MALE = 1
	}

	public class Action
	{
		private class Item
		{
			private string name;

			private string file;

			private CHARA attachChara;

			private string attachParent;

			private GameObject obj;

			public Item(XmlNode node)
			{
				string val = string.Empty;
				XML_Utility.GetAttribute(ref name, node, "name");
				XML_Utility.GetAttribute(ref file, node, "file");
				XML_Utility.GetAttribute(ref val, node, "attachChara");
				XML_Utility.GetAttribute(ref attachParent, node, "attachParent");
				if (val == "Male")
				{
					attachChara = CHARA.MALE;
				}
				else
				{
					attachChara = CHARA.FEMALE;
				}
			}

			public void Setup(Transform femaleRoot, Transform maleRoot)
			{
				string assetBundleName = "aibu";
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAsset(assetBundleName, file, typeof(GameObject));
				if (assetBundleLoadAssetOperation != null && !assetBundleLoadAssetOperation.IsEmpty())
				{
					GameObject asset = assetBundleLoadAssetOperation.GetAsset<GameObject>();
					obj = Object.Instantiate(asset);
				}
				AssetBundleManager.UnloadAssetBundle(assetBundleName);
				Transform transform = ((attachChara != CHARA.FEMALE) ? maleRoot : femaleRoot);
				Transform parent = ASA_Utility.FindTransform(transform, attachParent);
				obj.transform.SetParent(parent, false);
				obj.transform.localPosition = Vector3.zero;
				obj.transform.localRotation = Quaternion.identity;
				Show(false);
			}

			public void Show(bool show)
			{
				obj.SetActive(show);
			}
		}

		private class IK
		{
			private CHARA chara;

			private FullBodyBipedChain chain;

			private CHARA targetChara;

			private string targetName;

			private string poleVector;

			private Transform tgtTrans;

			private Transform pvTrans;

			public IK(XmlNode node)
			{
				string val = string.Empty;
				string val2 = string.Empty;
				string val3 = string.Empty;
				XML_Utility.GetAttribute(ref val, node, "chara");
				XML_Utility.GetAttribute(ref val2, node, "chain");
				XML_Utility.GetAttribute(ref val3, node, "targetChara");
				XML_Utility.GetAttribute(ref targetName, node, "targetName");
				XML_Utility.GetAttribute(ref poleVector, node, "poleVector");
				if (val == "Male")
				{
					chara = CHARA.MALE;
				}
				else
				{
					chara = CHARA.FEMALE;
				}
				switch (val2)
				{
				case "LeftArm":
					chain = FullBodyBipedChain.LeftArm;
					break;
				case "RightArm":
					chain = FullBodyBipedChain.RightArm;
					break;
				case "LeftLeg":
					chain = FullBodyBipedChain.LeftLeg;
					break;
				case "RightLeg":
					chain = FullBodyBipedChain.RightLeg;
					break;
				}
				if (val3 == "Male")
				{
					targetChara = CHARA.MALE;
				}
				else
				{
					targetChara = CHARA.FEMALE;
				}
			}

			public void Setup(Transform femaleRoot, Transform maleRoot)
			{
				Transform transform = ((chara != CHARA.FEMALE) ? maleRoot : femaleRoot);
				Transform transform2 = ((targetChara != CHARA.FEMALE) ? maleRoot : femaleRoot);
				tgtTrans = ASA_Utility.FindTransform(transform2, targetName);
				pvTrans = ASA_Utility.FindTransform(transform, poleVector);
			}

			public void On(FBIK_Manager femaleIK, FBIK_Manager maleIK)
			{
				FBIK_Manager fBIK_Manager = ((chara != CHARA.FEMALE) ? maleIK : femaleIK);
				fBIK_Manager.SetChain(chain, tgtTrans, pvTrans, 1f, 20f);
			}

			public void Off(FBIK_Manager femaleIK, FBIK_Manager maleIK)
			{
				FBIK_Manager fBIK_Manager = ((chara != CHARA.FEMALE) ? maleIK : femaleIK);
				fBIK_Manager.SetChain(chain, tgtTrans, pvTrans, 0f, 20f);
			}
		}

		public string name;

		private List<Item> items = new List<Item>();

		private List<IK> iks = new List<IK>();

		public Action(XmlNode node)
		{
			XML_Utility.GetAttribute(ref name, node, "name");
			foreach (XmlNode childNode in node.ChildNodes)
			{
				if (childNode.Name == "IK")
				{
					IK item = new IK(childNode);
					iks.Add(item);
				}
				else if (childNode.Name == "Item")
				{
					Item item2 = new Item(childNode);
					items.Add(item2);
				}
			}
		}

		public void Setup(Transform femaleRoot, Transform maleRoot)
		{
			foreach (Item item in items)
			{
				item.Setup(femaleRoot, maleRoot);
			}
			foreach (IK ik in iks)
			{
				ik.Setup(femaleRoot, maleRoot);
			}
		}

		public void ChangeIn(FBIK_Manager femaleIK, FBIK_Manager maleIK)
		{
			foreach (Item item in items)
			{
				item.Show(true);
			}
			foreach (IK ik in iks)
			{
				ik.On(femaleIK, maleIK);
			}
		}

		public void ChangeOut(FBIK_Manager femaleIK, FBIK_Manager maleIK)
		{
			foreach (Item item in items)
			{
				item.Show(false);
			}
			foreach (IK ik in iks)
			{
				ik.Off(femaleIK, maleIK);
			}
		}
	}

	private List<Action> actions = new List<Action>();

	public CaressData(TextAsset xml)
	{
		LoadXML(xml);
	}

	private void LoadXML(TextAsset xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml.text);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Action")
			{
				Action item = new Action(childNode);
				actions.Add(item);
			}
		}
	}

	public void Setup(Transform femaleRoot, Transform maleRoot)
	{
		foreach (Action action in actions)
		{
			action.Setup(femaleRoot, maleRoot);
		}
	}

	public int GetActNum()
	{
		return actions.Count;
	}

	public void ChangeAct(FBIK_Manager femaleIK, FBIK_Manager maleIK, int prev, int next)
	{
		actions[prev].ChangeOut(femaleIK, maleIK);
		actions[next].ChangeIn(femaleIK, maleIK);
	}

	public Action GetAction(int no)
	{
		return actions[no];
	}
}
