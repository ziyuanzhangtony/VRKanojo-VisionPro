using System.Collections.Generic;
using UnityEngine;

public class FeelHit
{
	private class FeelHitInfo
	{
		public Vector2 area;

		public float rate;
	}

	private class FeelInfo
	{
		public List<Vector2> lstHit = new List<Vector2>();

		public List<FeelHitInfo> lstHitArea = new List<FeelHitInfo>();

		public List<float> lstChangeTime = new List<float>();

		public List<float> lstChangeDeltaTime = new List<float>();

		public void CreateHit()
		{
			foreach (FeelHitInfo item2 in lstHitArea)
			{
				Vector2 item = default(Vector2);
				item.x = Random.Range(5, 95 - (int)item2.rate);
				item.y = item.x + item2.rate;
				lstHit.Add(item);
			}
		}

		public bool ChangeHit(int _state)
		{
			if (_state >= lstChangeTime.Count || _state >= lstChangeDeltaTime.Count || _state >= lstHitArea.Count || _state >= lstHit.Count)
			{
				return false;
			}
			List<float> list2;
			List<float> list = (list2 = lstChangeDeltaTime);
			int index2;
			int index = (index2 = _state);
			float num = list2[index2];
			list[index] = num + Time.deltaTime;
			if (lstChangeDeltaTime[_state] >= lstChangeTime[_state])
			{
				lstChangeTime[_state] = Random.Range(lstHitArea[_state].area.x, lstHitArea[_state].area.y);
				lstChangeDeltaTime[_state] = 0f;
				Vector2 value = lstHit[_state];
				value.x = Random.Range(5, 95 - (int)lstHitArea[_state].rate);
				value.y = value.x + lstHitArea[_state].rate;
				lstHit[_state] = value;
			}
			return true;
		}

		public void InitTime()
		{
			lstChangeTime.Clear();
			lstChangeDeltaTime.Clear();
			foreach (FeelHitInfo item in lstHitArea)
			{
				lstChangeTime.Add(Random.Range(item.area.x, item.area.y));
				lstChangeDeltaTime.Add(0f);
			}
		}

		public Vector2 Get(int _state)
		{
			if (_state >= lstHit.Count)
			{
				return new Vector2(1.1f, 1.1f);
			}
			return lstHit[_state] * 0.01f;
		}
	}

	private List<List<FeelInfo>> lstHitInfo = new List<List<FeelInfo>>();

	public bool Init(string _strAssetFolderPath, int _personality)
	{
		string text = GlobalMethod.LoadAllListText(_strAssetFolderPath, "FeelHit");
		if (text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		int num = _personality * 4;
		if (_personality > 9)
		{
			for (int i = 40; i < length; i += 4)
			{
				int num2 = int.Parse(data[i, 0]);
				if (_personality == num2)
				{
					num = i;
					break;
				}
			}
		}
		if (length <= num)
		{
			GlobalMethod.DebugLog("リストに性格が足りません");
			return false;
		}
		if (length < num + 4)
		{
			GlobalMethod.DebugLog("行数が足りません");
			return false;
		}
		for (int j = 1; j < length2; j += 3)
		{
			List<FeelInfo> list = new List<FeelInfo>();
			for (int k = 0; k < 2; k++)
			{
				FeelInfo feelInfo = new FeelInfo();
				for (int l = 0; l < 3; l++)
				{
					FeelHitInfo feelHitInfo = new FeelHitInfo();
					string[] array = data[num + k * 2, j + l].Split('/');
					feelHitInfo.area = new Vector2(float.Parse(array[0]), float.Parse(array[1]));
					feelHitInfo.rate = float.Parse(data[num + k * 2 + 1, j + l]);
					feelInfo.lstHitArea.Add(feelHitInfo);
				}
				list.Add(feelInfo);
			}
			lstHitInfo.Add(list);
		}
		foreach (List<FeelInfo> item in lstHitInfo)
		{
			foreach (FeelInfo item2 in item)
			{
				item2.CreateHit();
				item2.InitTime();
			}
		}
		return true;
	}

	public void InitTime()
	{
		for (int i = 0; i < lstHitInfo.Count; i++)
		{
			List<FeelInfo> list = lstHitInfo[i];
			for (int j = 0; j < list.Count; j++)
			{
				list[j].InitTime();
			}
		}
	}

	private bool isAttribute(List<int> _lstSystem, int _attribute)
	{
		if (_lstSystem.Count == 0)
		{
			return false;
		}
		switch (_attribute)
		{
		case 1:
			return true;
		case 2:
			if (!_lstSystem.Contains(5))
			{
				break;
			}
			return true;
		case 3:
			if (!_lstSystem.Contains(4))
			{
				break;
			}
			return true;
		case 4:
			if (!_lstSystem.Contains(2))
			{
				break;
			}
			return true;
		case 5:
			if (!_lstSystem.Contains(3))
			{
				break;
			}
			return true;
		case 6:
			if (!_lstSystem.Contains(7))
			{
				break;
			}
			return true;
		case 7:
			if (!_lstSystem.Contains(6))
			{
				break;
			}
			return true;
		case 8:
			if (!_lstSystem.Contains(0))
			{
				break;
			}
			return true;
		case 12:
			if (!_lstSystem.Contains(1))
			{
				break;
			}
			return true;
		}
		return false;
	}
}
