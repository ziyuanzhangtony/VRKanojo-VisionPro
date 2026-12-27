using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace VRKanojo
{
	public class CommandStartVoice : InteractiveCommand
	{
		public static string tag = "start voice";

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
			if (_dic["asset"].Length == 0 || _dic["file"].Length == 0)
			{
				return true;
			}
			float pitch = ((!_dic.ContainsKey("type")) ? Singleton<ADV>.Instance.voicePitch : 1f);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (!_dic.ContainsKey("Loop"))
			{
				Singleton<Voice>.Instance.OnecePlay(voiceTrans: female.chaBody.objHeadBone.transform, no: 0, assetBundleName: _dic["asset"], assetName: _dic["file"], pitch: pitch);
			}
			else
			{
				Singleton<Voice>.Instance.LoopPlay(voiceTrans: female.chaBody.objHeadBone.transform, no: 0, assetBundleName: _dic["asset"], assetName: _dic["file"], pitch: pitch);
			}
			if (_dic.ContainsKey("FaceAnimeName"))
			{
				float transitionDuration = 0.5f;
				if (_dic.ContainsKey("FadeFixTime"))
				{
					transitionDuration = float.Parse(_dic["FadeFixTime"]);
				}
				female.chaBody.animFace.CrossFadeInFixedTime(_dic["FaceAnimeName"], transitionDuration, 0);
			}
			InteractiveCommand value = null;
			if (Singleton<InteractiveCommandController>.Instance.commandList.TryGetValue(CommandSetFacialExpression.tag, out value))
			{
				value.Func(_dic, _line);
			}
			if (Singleton<InteractiveCommandController>.Instance.commandList.TryGetValue(CommandSetAnime.tag, out value))
			{
				value.Func(_dic, _line);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("asset", _list[num++]);
			dictionary.Add("file", _list[num++]);
			for (num = 3; num < _list.Count; num++)
			{
				Match match = Regex.Match(_list[num], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
