using System.Collections.Generic;
using IllusionUtility.GetUtility;
using UnityEngine;

namespace SceneAssist
{
	public class ItemHolder : MonoBehaviour
	{
		public List<GameObject> listItem = new List<GameObject>();

		public CharFemale CharFemale { get; private set; }

		public AnimatorStateInfo NowState
		{
			get
			{
				return CharFemale.getAnimatorStateInfo(0);
			}
		}

		public void PlayAnime(string _name, int _layer = 0, bool cross = true)
		{
			CharFemale.setPlay(_name, _layer, cross);
		}

		public bool LoadItem(string _asset, string _file, string _parent)
		{
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<GameObject>(_asset, _file, string.Empty);
			if (assetBundleLoadAssetOperation == null)
			{
				return false;
			}
			GameObject asset = assetBundleLoadAssetOperation.GetAsset<GameObject>();
			if (null == asset)
			{
				Debug.LogError("そんなのねーです");
				return false;
			}
			asset = Object.Instantiate(asset);
			AssetBundleManager.UnloadAssetBundle(_asset);
			GameObject gameObject = CharFemale.femaleBody.objBone.transform.FindLoop(_parent);
			if ((bool)gameObject)
			{
				asset.transform.SetParent(gameObject.transform, false);
			}
			else
			{
				asset.transform.SetParent(CharFemale.transform);
			}
			listItem.Add(asset);
			return true;
		}

		public void ReleaseItem(string _name)
		{
			int num = listItem.FindIndex((GameObject o) => o.name == _name);
			if (num >= 0)
			{
				GameObject obj = listItem[num];
				Object.Destroy(obj);
				listItem.RemoveAt(num);
			}
		}

		public void ReleaseAllItem()
		{
			if (listItem == null)
			{
				return;
			}
			for (int i = 0; i < listItem.Count; i++)
			{
				if (listItem[i] != null)
				{
					Object.Destroy(listItem[i]);
				}
			}
			listItem.Clear();
		}

		public void SetVisible(bool _visible)
		{
			for (int i = 0; i < listItem.Count; i++)
			{
				if (!(listItem[i] == null) && listItem[i].activeSelf != _visible)
				{
					listItem[i].SetActive(_visible);
				}
			}
		}

		private void Awake()
		{
			CharFemale = GetComponent<CharFemale>();
		}

		private void OnDestroy()
		{
			ReleaseAllItem();
		}
	}
}
