using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;

public sealed class OutputLog
{
	[Conditional("OUTPUT_LOG")]
	public static void AddMessage(string logMsg, byte unityLog = 0, bool clear = false, string textName = "")
	{
		switch (unityLog)
		{
		case 1:
			UnityEngine.Debug.Log(logMsg);
			break;
		case 2:
			UnityEngine.Debug.LogWarning(logMsg);
			break;
		case 3:
			UnityEngine.Debug.LogError(logMsg);
			break;
		}
		string path = Application.dataPath + "/" + ((!(textName == string.Empty)) ? textName : "OutputLog.txt");
		FileMode mode = ((!clear) ? FileMode.Append : FileMode.Create);
		using (FileStream stream = new FileStream(path, mode, FileAccess.Write))
		{
			using (StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8))
			{
				streamWriter.Write(logMsg);
				streamWriter.Write("\n");
			}
		}
	}
}
