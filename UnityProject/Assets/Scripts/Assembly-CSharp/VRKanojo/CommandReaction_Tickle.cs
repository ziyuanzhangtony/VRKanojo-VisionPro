using System.Collections.Generic;

namespace VRKanojo
{
	public class CommandReaction_Tickle : InteractiveCommand
	{
		public static string tag = "reaction tickle";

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
			if (Singleton<InteractiveCommandController>.Instance.Interactive_reaction == null)
			{
				Singleton<InteractiveCommandController>.Instance.Interactive_reaction = new ReactionList();
			}
			Singleton<InteractiveCommandController>.Instance.Interactive_reaction.Add_TouchCol(ReactionType.VoiceMotion, string.Empty, _dic["colName"], _dic["voice"], _dic["motion"], 2);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("colName", _list[num++]);
			dictionary.Add("voice", _list[num++]);
			dictionary.Add("motion", _list[num++]);
			return dictionary;
		}
	}
}
