using System.Collections.Generic;
using Manager;

namespace ADVSystem
{
	public class CommandLoadTransformChara : Command
	{
		public static string tag = "load transform chara";

		public string Tag
		{
			get
			{
				return tag;
			}
		}

		public bool IsBefore
		{
			get
			{
				return false;
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<TransformInfoData>(_dic["assetbundle"], _dic["file"], string.Empty);
			if (assetBundleLoadAssetOperation != null && !assetBundleLoadAssetOperation.IsEmpty())
			{
				TransformInfoData asset = assetBundleLoadAssetOperation.GetAsset<TransformInfoData>();
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				asset.Reflect(female.femaleBody.objTop.transform);
			}
			AssetBundleManager.UnloadAssetBundle(_dic["assetbundle"]);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("assetbundle", _list[num++]);
			dictionary.Add("file", _list[num++]);
			return dictionary;
		}
	}
}
