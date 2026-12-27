using System.Collections.Generic;

namespace ADVSystem
{
	public interface Command
	{
		string Tag { get; }

		bool IsBefore { get; }

		bool Func(Dictionary<string, string> _dic, int _line);

		Dictionary<string, string> Analysis(List<string> _list);
	}
}
