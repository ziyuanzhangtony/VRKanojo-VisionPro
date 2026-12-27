using System;
using System.Collections.Generic;
using UnityEngine;

public class H_Lookat_dan : MonoBehaviour
{
	[Serializable]
	public class ShapeInfo
	{
		public int shape;

		public Vector3 minPos;

		public Vector3 maxPos;
	}

	[Serializable]
	public class MotionLookAtList
	{
		public string strMotion;

		public string strLookAtNull;

		public bool bTopStick;

		public List<ShapeInfo> lstShape = new List<ShapeInfo>();
	}

	private CharFemale female;

	private CharMale male;

	public List<MotionLookAtList> lstLookAt = new List<MotionLookAtList>();

	public string strPlayMotion = string.Empty;

	public Transform transLookAtNull;

	public bool bTopStick;

	public List<ShapeInfo> lstShape = new List<ShapeInfo>();

	public void Init(CharMale _male, CharFemale _female)
	{
		female = _female;
		male = _male;
	}

	public bool LoadList(string _pathAssetFolder, string _pathFile)
	{
		Release();
		if (_pathFile == string.Empty)
		{
			return false;
		}
		string text = GlobalMethod.LoadAllListText(_pathAssetFolder, _pathFile);
		if (text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			MotionLookAtList motionLookAtList = new MotionLookAtList();
			motionLookAtList.strMotion = data[i, 0];
			motionLookAtList.strLookAtNull = data[i, 1];
			motionLookAtList.bTopStick = data[i, 2] == "1";
			for (int j = 3; j < length2; j += 13)
			{
				ShapeInfo shapeInfo = new ShapeInfo();
				int num = 0;
				int result = 0;
				if (!int.TryParse(data[i, j + num++], out result))
				{
					break;
				}
				shapeInfo.shape = result;
				shapeInfo.minPos = new Vector3(float.Parse(data[i, j + num++]), float.Parse(data[i, j + num++]), float.Parse(data[i, j + num++]));
				shapeInfo.maxPos = new Vector3(float.Parse(data[i, j + num++]), float.Parse(data[i, j + num++]), float.Parse(data[i, j + num++]));
				motionLookAtList.lstShape.Add(shapeInfo);
			}
			lstLookAt.Add(motionLookAtList);
		}
		if (lstLookAt.Count != 0)
		{
			setInfo(lstLookAt[0]);
		}
		return true;
	}

	public void Release()
	{
		lstLookAt.Clear();
		strPlayMotion = string.Empty;
		transLookAtNull = null;
		bTopStick = false;
		male.LookAt(null, false);
	}

	private void LateUpdate()
	{
		if (!(male == null) && !(female == null) && !(male.chaBody.objBone == null) && !(female.chaBody.objBone == null))
		{
			setLookAt();
			male.LookAt(transLookAtNull, bTopStick);
		}
	}

	private bool setLookAt()
	{
		if (female.nowMotionName.Equals(strPlayMotion))
		{
			return true;
		}
		foreach (MotionLookAtList item in lstLookAt)
		{
			if (!female.nowMotionName.Equals(item.strMotion))
			{
				continue;
			}
			setInfo(item);
			break;
		}
		return true;
	}

	private bool setInfo(MotionLookAtList _list)
	{
		if (_list == null)
		{
			return false;
		}
		strPlayMotion = _list.strMotion;
		if (_list.strLookAtNull == string.Empty)
		{
			transLookAtNull = null;
			lstShape.Clear();
		}
		else if (female.femaleBody.dictTransBone.ContainsKey(_list.strLookAtNull))
		{
			GameObject gameObject = female.femaleBody.dictTransBone[_list.strLookAtNull].gameObject;
			transLookAtNull = ((!(gameObject != null)) ? null : gameObject.transform);
			lstShape = _list.lstShape;
		}
		bTopStick = _list.bTopStick;
		return true;
	}
}
