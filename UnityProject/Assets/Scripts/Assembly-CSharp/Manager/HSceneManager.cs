using System.Collections.Generic;

namespace Manager
{
	public class HSceneManager : Singleton<HSceneManager>
	{
		public CharFemale female;

		public string pngFemale;

		public string pngMale;

		public int numMap;

		public int numEvent;

		public int numStartVoice = -1;

		public int maleFinish;

		public int femaleFinish;

		public bool isCtrl;

		public HashSet<string> hashUseAssetBundle = new HashSet<string>();

		public void SetEventInfo(int _event, int _voice = -1)
		{
			Debug.Log("__SetEventInfo:" + _event + ":" + _voice);
			numEvent = _event;
			numStartVoice = _voice;
		}
	}
}
