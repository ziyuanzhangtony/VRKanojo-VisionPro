using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace ADVSystem
{
	public class CommandVoice : Command
	{
		public static string tag = "voice";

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
			if (_dic["file"].Length == 0)
			{
				return true;
			}
			float pitch = ((!_dic.ContainsKey("type")) ? Singleton<ADV>.Instance.voicePitch : 1f);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			string soundFileName = Singleton<CommandController>.Instance.soundFileName;
			if (_dic.ContainsKey("loop"))
			{
				Singleton<Voice>.Instance.LoopPlay(0, soundFileName, _dic["file"], pitch, 0f, true, female.chaBody.objHeadBone.transform);
			}
			else
			{
				Singleton<Voice>.Instance.OnecePlay(0, soundFileName, _dic["file"], pitch, 0f, true, female.chaBody.objHeadBone.transform);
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
			Command value = null;
			if (Singleton<CommandController>.Instance.commandList.TryGetValue(CommandSetFacialExpression.tag, out value))
			{
				value.Func(_dic, _line);
			}
			if (Singleton<CommandController>.Instance.commandList.TryGetValue(CommandSetAnime.tag, out value))
			{
				value.Func(_dic, _line);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			string value = _list[i++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("file", _list[i++]);
			for (; i < _list.Count; i++)
			{
				Match match = Regex.Match(_list[i], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
