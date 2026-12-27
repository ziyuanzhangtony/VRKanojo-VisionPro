using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Manager
{
	public class Character : Singleton<Character>
	{
		public bool ignoreConfig;

		public int _MainTex;

		public int _Texture2;

		public int _Texture3;

		public int _Texture4;

		public int _Texture5;

		public int _Texture6;

		public int _Texture7;

		public int _Color;

		public int _Color2;

		public int _Color3;

		public int _Color4;

		public int _Color5;

		public int _Color6;

		public int _Color7;

		public int _SpecColor;

		public int _Metallic;

		public int _Smoothness;

		public int _BumpMap;

		public int _BlendNormalMap;

		public int _BlendNormalMapScale;

		public Dictionary<string, bool> dictLoadAssetBundleName = new Dictionary<string, bool>();

		public bool loadAssetBundle;

		public CharaListInfo charaListInfo { get; private set; }

		public Dictionary<string, Material> dictSiruMaterial { get; private set; }

		public SortedDictionary<int, CharFemale> dictFemale { get; private set; }

		public SortedDictionary<int, CharMale> dictMale { get; private set; }

		public void BeginLoadAssetBundle()
		{
			dictLoadAssetBundleName.Clear();
			loadAssetBundle = true;
		}

		public void AddLoadAssetBundle(string assetBundleName)
		{
			dictLoadAssetBundleName[assetBundleName] = true;
		}

		public void EndLoadAssetBundle()
		{
			foreach (KeyValuePair<string, bool> item in dictLoadAssetBundleName)
			{
				AssetBundleManager.UnloadAssetBundle(item.Key);
			}
			Resources.UnloadUnusedAssets();
			GC.Collect();
			dictLoadAssetBundleName.Clear();
			loadAssetBundle = false;
		}

		public CharFemale CreateFemale(GameObject parent, int id)
		{
			int num = SearchUnusedNo(1);
			GameObject gameObject = new GameObject("chaF" + num.ToString("00"));
			if ((bool)parent)
			{
				gameObject.transform.SetParent(parent.transform, false);
			}
			CharFemale charFemale = gameObject.AddComponent<CharFemale>();
			if ((bool)charFemale)
			{
				charFemale.Initialize(gameObject, id, num);
			}
			dictFemale.Add(num, charFemale);
			return charFemale;
		}

		public CharMale CreateMale(GameObject parent, int id = -1)
		{
			int num = SearchUnusedNo(0);
			GameObject gameObject = new GameObject("chaM" + num.ToString("00"));
			if ((bool)parent)
			{
				gameObject.transform.SetParent(parent.transform, false);
			}
			CharMale charMale = gameObject.AddComponent<CharMale>();
			if ((bool)charMale)
			{
				charMale.Initialize(gameObject, id, num);
			}
			dictMale.Add(num, charMale);
			return charMale;
		}

		public bool DeleteFemale(CharFemale cha)
		{
			foreach (KeyValuePair<int, CharFemale> item in dictFemale)
			{
				if (item.Value == cha)
				{
					if ((bool)item.Value)
					{
						UnityEngine.Object.Destroy(item.Value.gameObject);
					}
					dictFemale.Remove(item.Key);
					return true;
				}
			}
			return false;
		}

		public bool DeleteMale(CharMale cha)
		{
			foreach (KeyValuePair<int, CharMale> item in dictMale)
			{
				if (item.Value == cha)
				{
					if ((bool)item.Value)
					{
						UnityEngine.Object.Destroy(item.Value.gameObject);
					}
					dictMale.Remove(item.Key);
					return true;
				}
			}
			return false;
		}

		public void DeleteFemaleAll()
		{
			foreach (KeyValuePair<int, CharFemale> item in dictFemale)
			{
				if ((bool)item.Value)
				{
					UnityEngine.Object.Destroy(item.Value.gameObject);
				}
			}
			dictFemale.Clear();
		}

		public void DeleteMaleAll()
		{
			foreach (KeyValuePair<int, CharMale> item in dictMale)
			{
				if ((bool)item.Value)
				{
					UnityEngine.Object.Destroy(item.Value.gameObject);
				}
			}
			dictMale.Clear();
		}

		public CharMale GetMale(int _id)
		{
			try
			{
				if (dictMale.ContainsKey(_id))
				{
					return dictMale[_id];
				}
				return null;
			}
			catch (ArgumentNullException)
			{
			}
			catch (InvalidOperationException)
			{
			}
			return null;
		}

		public CharFemale GetFemale(int _id)
		{
			try
			{
				return dictFemale.First((KeyValuePair<int, CharFemale> v) => v.Value.CharID == _id).Value;
			}
			catch (ArgumentNullException)
			{
			}
			catch (InvalidOperationException)
			{
			}
			return null;
		}

		public static void ChangeRootParentFemale(CharFemale female, GameObject newParent)
		{
			if (!(null == female))
			{
				female.gameObject.transform.SetParent(newParent.transform, false);
			}
		}

		public static void ChangeRootParentMale(CharMale male, GameObject newParent)
		{
			if (!(null == male))
			{
				male.gameObject.transform.SetParent(newParent.transform, false);
			}
		}

		protected new void Awake()
		{
			if (!CheckInstance())
			{
				return;
			}
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			charaListInfo = new CharaListInfo();
			dictSiruMaterial = new Dictionary<string, Material>();
			dictFemale = new SortedDictionary<int, CharFemale>();
			dictMale = new SortedDictionary<int, CharMale>();
			charaListInfo.LoadListInfoAll();
			string[,] array = new string[11, 2]
			{
				{ "sakura_m_siru_face_min", "sakura_m_siru_face_max" },
				{ "sakura_m_siru_bero_min", "sakura_m_siru_bero_max" },
				{ "sakura_m_body_siru_mune_min", "sakura_m_body_siru_mune_max" },
				{ "sakura_m_body_siru_senaka_min", "sakura_m_body_siru_senaka_max" },
				{ "sakura_m_body_siru_hara_min", "sakura_m_body_siru_hara_max" },
				{ "sakura_m_body_siru_handL_min", "sakura_m_body_siru_handL_max" },
				{ "sakura_m_body_siru_handR_min", "sakura_m_body_siru_handR_max" },
				{ "sakura_m_body_siru_kokan_min", "sakura_m_body_siru_kokan_max" },
				{ "sakura_m_body_siru_hip_min", "sakura_m_body_siru_hip_max" },
				{ "sakura_m_body_siru_legL_min", "sakura_m_body_siru_legL_max" },
				{ "sakura_m_body_siru_legR_min", "sakura_m_body_siru_legR_max" }
			};
			string assetBundleName = "mat/chara_00.unity3d";
			int num = 0;
			foreach (object value in Enum.GetValues(typeof(CharDefine.SiruParts)))
			{
				for (int i = 0; i < 2; i++)
				{
					string key = value.ToString() + (i + 1).ToString("00");
					dictSiruMaterial[key] = CommonLib.LoadAsset<Material>(assetBundleName, array[num, i], false, string.Empty);
				}
				num++;
			}
			AssetBundleManager.UnloadAssetBundle(assetBundleName);
			_MainTex = Shader.PropertyToID("_MainTex");
			_Texture2 = Shader.PropertyToID("_Texture2");
			_Texture3 = Shader.PropertyToID("_Texture3");
			_Texture4 = Shader.PropertyToID("_Texture4");
			_Texture5 = Shader.PropertyToID("_Texture5");
			_Texture6 = Shader.PropertyToID("_Texture6");
			_Texture7 = Shader.PropertyToID("_Texture7");
			_Color = Shader.PropertyToID("_Color");
			_Color2 = Shader.PropertyToID("_Color2");
			_Color3 = Shader.PropertyToID("_Color3");
			_Color4 = Shader.PropertyToID("_Color4");
			_Color5 = Shader.PropertyToID("_Color5");
			_Color6 = Shader.PropertyToID("_Color6");
			_Color7 = Shader.PropertyToID("_Color7");
			_SpecColor = Shader.PropertyToID("_SpecColor");
			_Metallic = Shader.PropertyToID("_Metallic");
			_Smoothness = Shader.PropertyToID("_Smoothness");
			_BumpMap = Shader.PropertyToID("_BumpMap");
			_BlendNormalMap = Shader.PropertyToID("_BlendNormalMap");
			_BlendNormalMapScale = Shader.PropertyToID("_BlendNormalMapScale");
		}

		private int SearchUnusedNo(byte sex)
		{
			int num = 0;
			if (sex == 1)
			{
				using (SortedDictionary<int, CharFemale>.Enumerator enumerator = dictFemale.GetEnumerator())
				{
					while (enumerator.MoveNext() && num == enumerator.Current.Key)
					{
						num++;
					}
				}
				return num;
			}
			using (SortedDictionary<int, CharMale>.Enumerator enumerator2 = dictMale.GetEnumerator())
			{
				while (enumerator2.MoveNext() && num == enumerator2.Current.Key)
				{
					num++;
				}
			}
			return num;
		}
	}
}
