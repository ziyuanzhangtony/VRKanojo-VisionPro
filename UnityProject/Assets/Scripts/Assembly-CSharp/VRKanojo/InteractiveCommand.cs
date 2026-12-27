using System.Collections.Generic;

namespace VRKanojo
{
	public interface InteractiveCommand
	{
		string Tag { get; }

		bool IsBefore { get; }

		bool Func(Dictionary<string, string> _dic, int _line);

		Dictionary<string, string> Analysis(List<string> _list);
	}
}
