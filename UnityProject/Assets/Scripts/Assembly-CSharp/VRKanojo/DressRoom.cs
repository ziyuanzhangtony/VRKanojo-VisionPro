using System.Collections;
using System.Collections.Generic;
using ADVSystem;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class DressRoom : VK_SceneBase
	{
		[SerializeField]
		[Header("---Init Position--------------")]
		private Transform cameraInitPos;

		[Header("---Female On / Off--------------")]
		[SerializeField]
		private bool femaleOn;

		[SerializeField]
		[Header("---For Trans--------------")]
		private Transform DressBox_t_L_;

		[SerializeField]
		private Transform DressBox_t_R_;

		[SerializeField]
		private Transform DressBox_t_00_;

		[SerializeField]
		private Transform DressBox_t_01_;

		[SerializeField]
		private Transform DressBox_t_02_;

		[SerializeField]
		private Transform DressBox_t_03_;

		[SerializeField]
		private Transform DressBox_t_headphone_;

		[SerializeField]
		private Transform DressBox_t_head_;

		[SerializeField]
		private Transform DressBox_t_torso_;

		[SerializeField]
		private Canvas DressBox_Pad_Canvas_;

		[Header("---Game Object--------------")]
		[SerializeField]
		private GameObject Controller_torso00Change;

		private Dictionary<int, ListTypeFbx> dictDressBox00 = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictDressBox01 = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictDressBox02 = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictDressBox03 = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictDressBoxL = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictDressBoxR = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictDressBoxHead = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, ListTypeFbx> dictTorso00 = new Dictionary<int, ListTypeFbx>();

		private Dictionary<int, List<GameObject>> dictDressOBJs = new Dictionary<int, List<GameObject>>();

		private int nowPage_BoxL;

		private int nowPage_BoxR;

		private int nowPage_Box00;

		private int nowPage_Box01;

		private int nowPage_Box02;

		private int nowPage_Box03;

		private int nowPage_Torso00;

		private int maxPage_BoxL;

		private int maxPage_BoxR;

		private int maxPage_Box00;

		private int maxPage_Box01;

		private int maxPage_Box02;

		private int maxPage_Box03;

		private int maxPage_Torso00;

		private int limitPage_BoxL = 24;

		private int limitPage_BoxR = 12;

		private int limitPage_Box00 = 6;

		private int limitPage_Box01 = 3;

		private int limitPage_Box02 = 3;

		private int limitPage_Box03 = 3;

		private CharFemale chaFemale;

		private new void Start()
		{
			base.Start();
			DressBox_t_torso_.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
			Singleton<Game>.Instance.changeClothCount++;
			if ((bool)Singleton<Manager.Scene>.Instance)
			{
				Singleton<Manager.Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
				Singleton<Manager.Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation);
			}
			if (femaleOn)
			{
				chaFemale = Singleton<Character>.Instance.GetFemale(0);
				if (chaFemale == null)
				{
					chaFemale = Singleton<Character>.Instance.CreateFemale(Singleton<Manager.Scene>.Instance.commonSpace, 0);
				}
				chaFemale.Load();
				chaFemale.LoadAnimation("custom/cf_anim_custom.unity3d", "edit_F");
				chaFemale.chaBody.objTop.transform.localPosition = new Vector3(-2.404f, 0.006f, -1.114f);
				chaFemale.chaBody.objTop.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
				chaFemale.SetClothSimulator();
				ChangeClothState();
			}
			CommandHelper.Instance.StartCoroutine(StartBGM());
			if (null != DressBox_Pad_Canvas_)
			{
				DressBox_Pad_Canvas_.enabled = true;
			}
			List<string> list = new List<string>();
			LoadListInfoAll(list);
			Dictionary<int, ListTypeFbx> femaleFbxList = Singleton<Character>.Instance.charaListInfo.GetFemaleFbxList(CharaListInfo.TypeFemaleFbx.cf_f_top);
			if (femaleFbxList.Count != 0)
			{
				ListTypeFbx listTypeFbx = null;
				foreach (int key2 in femaleFbxList.Keys)
				{
					int key = key2;
					listTypeFbx = femaleFbxList[key];
					if (17 < listTypeFbx.Etc.Count && list.Contains(listTypeFbx.PrefabF))
					{
						switch (listTypeFbx.Etc[16])
						{
						case "tans_J_L":
							dictDressBoxL.Add(dictDressBoxL.Count, listTypeFbx);
							break;
						case "tans_J_R":
							dictDressBoxR.Add(dictDressBoxR.Count, listTypeFbx);
							break;
						case "tans_J_00":
							dictDressBox00.Add(dictDressBox00.Count, listTypeFbx);
							break;
						case "tans_J_01":
							dictDressBox01.Add(dictDressBox01.Count, listTypeFbx);
							break;
						case "tans_J_02":
							dictDressBox02.Add(dictDressBox02.Count, listTypeFbx);
							break;
						case "tans_J_03":
							dictDressBox03.Add(dictDressBox03.Count, listTypeFbx);
							break;
						case "tros_J_00":
							dictTorso00.Add(dictTorso00.Count, listTypeFbx);
							break;
						}
					}
				}
			}
			Dictionary<int, ListTypeFbx> femaleFbxList2 = Singleton<Character>.Instance.charaListInfo.GetFemaleFbxList(CharaListInfo.TypeFemaleFbx.cf_f_shorts);
			if (femaleFbxList2.Count != 0)
			{
				ListTypeFbx listTypeFbx2 = null;
				for (int i = 0; i < femaleFbxList2.Count; i++)
				{
					listTypeFbx2 = femaleFbxList2[i];
					if (17 < listTypeFbx2.Etc.Count && list.Contains(listTypeFbx2.PrefabF))
					{
						switch (listTypeFbx2.Etc[16])
						{
						case "tans_J_L":
							dictDressBoxL.Add(dictDressBoxL.Count, listTypeFbx2);
							break;
						case "tans_J_R":
							dictDressBoxR.Add(dictDressBoxR.Count, listTypeFbx2);
							break;
						case "tans_J_00":
							dictDressBox00.Add(dictDressBox00.Count, listTypeFbx2);
							break;
						case "tans_J_01":
							dictDressBox01.Add(dictDressBox01.Count, listTypeFbx2);
							break;
						case "tans_J_02":
							dictDressBox02.Add(dictDressBox02.Count, listTypeFbx2);
							break;
						case "tans_J_03":
							dictDressBox03.Add(dictDressBox03.Count, listTypeFbx2);
							break;
						case "tros_J_00":
							dictTorso00.Add(dictTorso00.Count, listTypeFbx2);
							break;
						}
					}
				}
			}
			Dictionary<int, ListTypeFbx> femaleFbxList3 = Singleton<Character>.Instance.charaListInfo.GetFemaleFbxList(CharaListInfo.TypeFemaleFbx.cf_f_socks);
			if (femaleFbxList3.Count != 0)
			{
				ListTypeFbx listTypeFbx3 = null;
				for (int j = 0; j < femaleFbxList3.Count; j++)
				{
					listTypeFbx3 = femaleFbxList3[j];
					if (17 < listTypeFbx3.Etc.Count && list.Contains(listTypeFbx3.PrefabF))
					{
						switch (listTypeFbx3.Etc[16])
						{
						case "tans_J_L":
							dictDressBoxL.Add(dictDressBoxL.Count, listTypeFbx3);
							break;
						case "tans_J_R":
							dictDressBoxR.Add(dictDressBoxR.Count, listTypeFbx3);
							break;
						case "tans_J_00":
							dictDressBox00.Add(dictDressBox00.Count, listTypeFbx3);
							break;
						case "tans_J_01":
							dictDressBox01.Add(dictDressBox01.Count, listTypeFbx3);
							break;
						case "tans_J_02":
							dictDressBox02.Add(dictDressBox02.Count, listTypeFbx3);
							break;
						case "tans_J_03":
							dictDressBox03.Add(dictDressBox03.Count, listTypeFbx3);
							break;
						case "tros_J_00":
							dictTorso00.Add(dictTorso00.Count, listTypeFbx3);
							break;
						}
					}
				}
			}
			Dictionary<int, ListTypeFbx> femaleFbxList4 = Singleton<Character>.Instance.charaListInfo.GetFemaleFbxList(CharaListInfo.TypeFemaleFbx.cf_f_panst);
			if (femaleFbxList4.Count != 0)
			{
				ListTypeFbx listTypeFbx4 = null;
				for (int k = 0; k < femaleFbxList4.Count; k++)
				{
					listTypeFbx4 = femaleFbxList4[k];
					if (17 < listTypeFbx4.Etc.Count && list.Contains(listTypeFbx4.PrefabF))
					{
						switch (listTypeFbx4.Etc[16])
						{
						case "tans_J_L":
							dictDressBoxL.Add(dictDressBoxL.Count, listTypeFbx4);
							break;
						case "tans_J_R":
							dictDressBoxR.Add(dictDressBoxR.Count, listTypeFbx4);
							break;
						case "tans_J_00":
							dictDressBox00.Add(dictDressBox00.Count, listTypeFbx4);
							break;
						case "tans_J_01":
							dictDressBox01.Add(dictDressBox01.Count, listTypeFbx4);
							break;
						case "tans_J_02":
							dictDressBox02.Add(dictDressBox02.Count, listTypeFbx4);
							break;
						case "tans_J_03":
							dictDressBox03.Add(dictDressBox03.Count, listTypeFbx4);
							break;
						case "tros_J_00":
							dictTorso00.Add(dictTorso00.Count, listTypeFbx4);
							break;
						}
					}
				}
			}
			Dictionary<int, ListTypeFbx> accessoryFbxList = Singleton<Character>.Instance.charaListInfo.GetAccessoryFbxList(CharaListInfo.TypeAccessoryFbx.ca_f_megane);
			if (accessoryFbxList.Count != 0)
			{
				ListTypeFbx listTypeFbx5 = null;
				for (int l = 0; l < accessoryFbxList.Count; l++)
				{
					listTypeFbx5 = accessoryFbxList[l];
					if (17 < listTypeFbx5.Etc.Count && list.Contains(listTypeFbx5.PrefabF))
					{
						switch (listTypeFbx5.Etc[16])
						{
						case "tans_J_L":
							dictDressBoxL.Add(dictDressBoxL.Count, listTypeFbx5);
							break;
						case "tans_J_R":
							dictDressBoxR.Add(dictDressBoxR.Count, listTypeFbx5);
							break;
						case "tans_J_00":
							dictDressBox00.Add(dictDressBox00.Count, listTypeFbx5);
							break;
						case "tans_J_01":
							dictDressBox01.Add(dictDressBox01.Count, listTypeFbx5);
							break;
						case "tans_J_02":
							dictDressBox02.Add(dictDressBox02.Count, listTypeFbx5);
							break;
						case "tans_J_03":
							dictDressBox03.Add(dictDressBox03.Count, listTypeFbx5);
							break;
						case "tros_J_00":
							dictTorso00.Add(dictTorso00.Count, listTypeFbx5);
							break;
						}
					}
				}
			}
			Dictionary<int, ListTypeFbx> accessoryFbxList2 = Singleton<Character>.Instance.charaListInfo.GetAccessoryFbxList(CharaListInfo.TypeAccessoryFbx.ca_f_head);
			if (accessoryFbxList2.Count != 0)
			{
				ListTypeFbx listTypeFbx6 = null;
				for (int m = 0; m < accessoryFbxList2.Count; m++)
				{
					listTypeFbx6 = accessoryFbxList2[m];
					if (17 < listTypeFbx6.Etc.Count && list.Contains(listTypeFbx6.PrefabF))
					{
						switch (listTypeFbx6.Etc[16])
						{
						case "tans_J_top":
							dictDressBoxHead.Add(dictDressBoxHead.Count, listTypeFbx6);
							break;
						}
					}
				}
			}
			maxPage_BoxL = dictDressBoxL.Count;
			maxPage_BoxR = dictDressBoxR.Count;
			maxPage_Box00 = dictDressBox00.Count;
			maxPage_Box01 = dictDressBox01.Count;
			maxPage_Box02 = dictDressBox02.Count;
			maxPage_Box03 = dictDressBox03.Count;
			maxPage_Torso00 = dictTorso00.Count;
			ChangeBox(0, 0);
			ChangeBox(1, 0);
			ChangeBox(2, 0);
			ChangeBox(3, 0);
			ChangeBox(4, 0);
			ChangeBox(5, 0);
			ChangeBox(6, 0);
			if (GlobalVRKanojo.isEnableSexMode)
			{
				ChangeBox(7, 0);
			}
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_release", 0.5f);
			}
			if (null != OVRInspector.instance.ModeEndButton_)
			{
				OVRInspector.instance.ModeEndButton_.onClick.AddListener(() =>
				{
					OnGoToTitle();
				});
			}
			if (maxPage_Torso00 <= 1 && Controller_torso00Change != null)
			{
				Controller_torso00Change.SetActive(false);
			}
			FadeIn(false);
		}

		private void SetDressBoxInner(string assetbundle_, string assetFile_, int pos_, int count_)
		{
			GameObject gameObject = CommonLib.LoadAsset<GameObject>(assetbundle_, assetFile_, true, string.Empty);
			Singleton<Character>.Instance.AddLoadAssetBundle(assetbundle_);
			if (!(null != gameObject))
			{
				return;
			}
			List<Vector3> list = new List<Vector3>();
			switch (pos_)
			{
			case 0:
				gameObject.transform.SetParent(DressBox_t_L_, false);
				break;
			case 1:
				gameObject.transform.SetParent(DressBox_t_R_, false);
				break;
			case 2:
				gameObject.transform.SetParent(DressBox_t_00_, false);
				list.Add(new Vector3(0.2f, 0.01f, 0.03f));
				list.Add(new Vector3(-0.045f, 0.01f, 0.03f));
				list.Add(new Vector3(-0.32f, 0.01f, 0.03f));
				list.Add(new Vector3(0.2f, 0.01f, 0.16f));
				list.Add(new Vector3(-0.045f, 0.01f, 0.16f));
				list.Add(new Vector3(-0.32f, 0.01f, 0.16f));
				break;
			case 3:
				gameObject.transform.SetParent(DressBox_t_01_, false);
				list.Add(new Vector3(0.2f, 0.02f, 0.1f));
				list.Add(new Vector3(-0.045f, 0.02f, 0.1f));
				list.Add(new Vector3(-0.32f, 0.02f, 0.1f));
				break;
			case 4:
				gameObject.transform.SetParent(DressBox_t_02_, false);
				list.Add(new Vector3(0.2f, 0.02f, 0.1f));
				list.Add(new Vector3(-0.045f, 0.02f, 0.1f));
				list.Add(new Vector3(-0.32f, 0.02f, 0.1f));
				break;
			case 5:
				gameObject.transform.SetParent(DressBox_t_03_, false);
				list.Add(new Vector3(0.2f, 0.02f, 0.1f));
				list.Add(new Vector3(-0.045f, 0.02f, 0.1f));
				list.Add(new Vector3(-0.32f, 0.02f, 0.1f));
				break;
			case 6:
				gameObject.transform.SetParent(DressBox_t_headphone_, false);
				break;
			case 7:
				gameObject.transform.SetParent(DressBox_t_torso_, false);
				break;
			}
			BoxCollider[] componentsInChildren = gameObject.GetComponentsInChildren<BoxCollider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (0 < list.Count)
				{
					componentsInChildren[i].gameObject.transform.localPosition = new Vector3(list[count_].x, list[count_].y, list[count_].z);
				}
				string s = componentsInChildren[i].gameObject.name;
				int num = int.Parse(s) / 1000;
				int id = int.Parse(s) % 1000;
				int num2 = num / 100;
				int num3 = num % 100;
				componentsInChildren[i].gameObject.AddComponent<VRInteractiveItem>();
				DressBoxItemController dressBoxItemController = componentsInChildren[i].gameObject.AddComponent<DressBoxItemController>();
				componentsInChildren[i].gameObject.SetLayer(LayerMask.NameToLayer("VRRaycastCommand"), false);
				Transform transform = componentsInChildren[i].transform.FindChild("check");
				if (!(null != transform))
				{
					continue;
				}
				dressBoxItemController.checkMeshRenderer_ = transform.GetComponent<MeshRenderer>();
				dressBoxItemController.checkMeshRenderer_.enabled = false;
				dressBoxItemController.ftinfo = componentsInChildren[i].gameObject.AddComponent<DressFbxTypeInfo>();
				dressBoxItemController.ftinfo.info = new ListTypeFbx();
				dressBoxItemController.ftinfo.info.Category = num;
				dressBoxItemController.ftinfo.info.Id = id;
				dressBoxItemController.ftinfo.TypeCate_ = num2;
				dressBoxItemController.ftinfo.TypeFbx_ = num3;
				switch (num2)
				{
				case 2:
					switch (num3)
					{
					case 5:
						dressBoxItemController.ftinfo.id_ = 0;
						break;
					case 6:
						dressBoxItemController.ftinfo.id_ = 1;
						break;
					case 7:
						dressBoxItemController.ftinfo.id_ = 2;
						break;
					case 8:
						dressBoxItemController.ftinfo.id_ = 3;
						break;
					case 9:
						dressBoxItemController.ftinfo.id_ = 4;
						break;
					case 10:
						dressBoxItemController.ftinfo.id_ = 5;
						break;
					case 11:
						dressBoxItemController.ftinfo.id_ = 6;
						break;
					case 12:
						dressBoxItemController.ftinfo.id_ = 7;
						break;
					case 13:
						dressBoxItemController.ftinfo.id_ = 8;
						break;
					case 14:
						dressBoxItemController.ftinfo.id_ = 9;
						break;
					case 15:
						dressBoxItemController.ftinfo.id_ = 10;
						break;
					}
					break;
				case 3:
					dressBoxItemController.ftinfo.id_ = num3 - 50;
					break;
				}
			}
			dictDressOBJs[pos_].Add(gameObject);
		}

		private void LoadListInfoAll(List<string> lst_)
		{
			List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("dressbox/");
			for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
			{
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset(assetBundleNameListFromPath[i], typeof(TextAsset));
				if (assetBundleLoadAssetOperation == null)
				{
					string message = "読み込みエラー\r\nassetBundleName：" + assetBundleNameListFromPath[i];
					Debug.LogWarning(message);
				}
				else
				{
					if (assetBundleLoadAssetOperation.IsEmpty())
					{
						continue;
					}
					TextAsset[] allAssets = assetBundleLoadAssetOperation.GetAllAssets<TextAsset>();
					if (allAssets == null || allAssets.Length == 0)
					{
						string message2 = "リストがない\r\nassetBundleName：" + assetBundleNameListFromPath[i];
						Debug.LogWarning(message2);
						continue;
					}
					TextAsset[] array = allAssets;
					foreach (TextAsset textAsset in array)
					{
						lst_.Add(textAsset.name);
					}
					AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
				}
			}
		}

		private IEnumerator StartBGM()
		{
			yield return new WaitForSeconds(1f);
			Singleton<Manager.Sound>.Instance.PlayBGM();
		}

		public void OnGoToTitle()
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				OVRInspector.instance.Hide();
				Singleton<Manager.Sound>.Instance.StopBGM(2f);
				StartCoroutine(ActivateButton("Title"));
			}
		}

		private IEnumerator ActivateButton(string sceneName)
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
				SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
			}
		}

		public void ChangeBox(int no_, int page_)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (dictDressOBJs.ContainsKey(no_))
			{
				if (dictDressOBJs[no_] != null)
				{
					foreach (GameObject item in dictDressOBJs[no_])
					{
						Object.Destroy(item);
					}
					dictDressOBJs[no_].Clear();
				}
			}
			else
			{
				dictDressOBJs[no_] = new List<GameObject>();
			}
			switch (no_)
			{
			case 0:
			{
				nowPage_BoxL = page_;
				num = nowPage_BoxL * limitPage_BoxL;
				num2 = num + limitPage_BoxL;
				if (maxPage_BoxL < num2)
				{
					num2 = maxPage_BoxL;
				}
				for (int l = num; l < num2; l++)
				{
					SetDressBoxInner(dictDressBoxL[l].Etc[17], dictDressBoxL[l].PrefabF, 0, num3);
					num3++;
				}
				break;
			}
			case 1:
			{
				nowPage_BoxR = page_;
				num = nowPage_BoxR * limitPage_BoxR;
				num2 = num + limitPage_BoxR;
				if (maxPage_BoxR < num2)
				{
					num2 = maxPage_BoxR;
				}
				for (int num4 = num; num4 < num2; num4++)
				{
					SetDressBoxInner(dictDressBoxR[num4].Etc[17], dictDressBoxR[num4].PrefabF, 1, num3);
					num3++;
				}
				break;
			}
			case 2:
			{
				nowPage_Box00 = page_;
				num = nowPage_Box00 * limitPage_Box00;
				num2 = num + limitPage_Box00;
				if (maxPage_Box00 < num2)
				{
					num2 = maxPage_Box00;
				}
				for (int j = num; j < num2; j++)
				{
					SetDressBoxInner(dictDressBox00[j].Etc[17], dictDressBox00[j].PrefabF, 2, num3);
					num3++;
				}
				break;
			}
			case 3:
			{
				nowPage_Box01 = page_;
				num = nowPage_Box01 * limitPage_Box01;
				num2 = num + limitPage_Box01;
				if (maxPage_Box01 < num2)
				{
					num2 = maxPage_Box01;
				}
				for (int n = num; n < num2; n++)
				{
					SetDressBoxInner(dictDressBox01[n].Etc[17], dictDressBox01[n].PrefabF, 3, num3);
					num3++;
				}
				break;
			}
			case 4:
			{
				nowPage_Box02 = page_;
				num = nowPage_Box02 * limitPage_Box02;
				num2 = num + limitPage_Box02;
				if (maxPage_Box02 < num2)
				{
					num2 = maxPage_Box02;
				}
				for (int num5 = num; num5 < num2; num5++)
				{
					SetDressBoxInner(dictDressBox02[num5].Etc[17], dictDressBox02[num5].PrefabF, 4, num3);
					num3++;
				}
				break;
			}
			case 5:
			{
				nowPage_Box03 = page_;
				num = nowPage_Box03 * limitPage_Box03;
				num2 = num + limitPage_Box03;
				if (maxPage_Box03 < num2)
				{
					num2 = maxPage_Box03;
				}
				for (int m = num; m < num2; m++)
				{
					SetDressBoxInner(dictDressBox03[m].Etc[17], dictDressBox03[m].PrefabF, 5, num3);
					num3++;
				}
				break;
			}
			case 6:
			{
				SetDressBoxInner("dressbox/00.unity3d", "tans_J_top", 6, 0);
				num = 0;
				num2 = dictDressBoxHead.Count;
				for (int k = num; k < num2; k++)
				{
					SetDressBoxInner(dictDressBoxHead[k].Etc[17], dictDressBoxHead[k].PrefabF, 6, num3);
					num3++;
				}
				break;
			}
			case 7:
			{
				nowPage_Torso00 += page_;
				if (nowPage_Torso00 < 0)
				{
					nowPage_Torso00 = 0;
				}
				if (maxPage_Torso00 <= nowPage_Torso00)
				{
					nowPage_Torso00 = maxPage_Torso00 - 1;
				}
				num = nowPage_Torso00;
				num2 = num + 1;
				if (maxPage_Torso00 <= num)
				{
					num2 = maxPage_Torso00;
				}
				for (int i = num; i < num2; i++)
				{
					SetDressBoxInner(dictTorso00[i].Etc[17], dictTorso00[i].PrefabF, 7, num3);
					num3++;
				}
				break;
			}
			}
		}

		private void ChangeClothState()
		{
			if (Manager.Config.EtcData.FemaleClothesState[0] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(0, Manager.Config.EtcData.FemaleClothesState[0]);
			}
			if (Manager.Config.EtcData.FemaleClothesState[1] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(1, Manager.Config.EtcData.FemaleClothesState[1]);
			}
			if (Manager.Config.EtcData.FemaleClothesState[2] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(2, Manager.Config.EtcData.FemaleClothesState[2]);
			}
			if (Manager.Config.EtcData.FemaleClothesState[3] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(3, Manager.Config.EtcData.FemaleClothesState[3]);
			}
			if (Manager.Config.EtcData.FemaleClothesState[10] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(10, Manager.Config.EtcData.FemaleClothesState[10]);
			}
			if (Manager.Config.EtcData.FemaleClothesState[9] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(9, Manager.Config.EtcData.FemaleClothesState[9]);
			}
			if (Manager.Config.EtcData.FemaleClothesState[11] != 3)
			{
				chaFemale.femaleClothes.SetClothesState(11, Manager.Config.EtcData.FemaleClothesState[11]);
			}
		}

		private void OnDestroy()
		{
			if (Singleton<Voice>.IsInstance())
			{
				Singleton<Voice>.Instance.StopAll();
			}
			if (Singleton<Map>.IsInstance())
			{
				Singleton<Map>.Instance.ReleaseMap();
			}
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			}
			if (null != OVRInspector.instance.ModeEndButton_)
			{
				OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
				{
					OnGoToTitle();
				});
			}
		}
	}
}
