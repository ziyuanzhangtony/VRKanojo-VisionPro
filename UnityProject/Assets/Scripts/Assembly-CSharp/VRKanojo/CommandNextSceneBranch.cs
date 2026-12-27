using System.Collections.Generic;
using Manager;

namespace VRKanojo
{
	public class CommandNextSceneBranch : InteractiveCommand
	{
		public static string tag = "scene branch";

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
			Singleton<InteractiveCommandController>.Instance.bUseSceneBranchFlag = true;
			Singleton<InteractiveCommandController>.Instance.fBranchGamePt = float.Parse(_dic["BranchPt"]);
			Singleton<InteractiveCommandController>.Instance.sBranchScene01nextFile = _dic["BranchScene01File"];
			Singleton<InteractiveCommandController>.Instance.sBranchScene01nextFileNo = _dic["BranchScene01No"];
			Singleton<InteractiveCommandController>.Instance.sBranchScene02nextFile = _dic["BranchScene02File"];
			Singleton<InteractiveCommandController>.Instance.sBranchScene02nextFileNo = _dic["BranchScene02No"];
			Singleton<ADV>.Instance.nextFile = Singleton<InteractiveCommandController>.Instance.sBranchScene02nextFile;
			Singleton<ADV>.Instance.nextFileNo = Singleton<InteractiveCommandController>.Instance.sBranchScene02nextFileNo;
			if (Manager.Config.IntputData.controlType == 0)
			{
				Singleton<ADV>.Instance.nextFile = Singleton<InteractiveCommandController>.Instance.sBranchScene01nextFile;
				Singleton<ADV>.Instance.nextFileNo = Singleton<InteractiveCommandController>.Instance.sBranchScene01nextFileNo;
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("BranchPt", _list[num++]);
			dictionary.Add("BranchScene01File", _list[num++]);
			dictionary.Add("BranchScene01No", _list[num++]);
			dictionary.Add("BranchScene02File", _list[num++]);
			dictionary.Add("BranchScene02No", _list[num++]);
			return dictionary;
		}
	}
}
