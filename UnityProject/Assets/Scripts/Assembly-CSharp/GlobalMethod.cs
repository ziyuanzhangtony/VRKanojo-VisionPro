using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FBSAssist;
using IllusionUtility.GetUtility;
using UnityEngine;
using Utility;

public class GlobalMethod
{
	public class RatioRand
	{
		public enum RandError
		{
			Error_None = -999999
		}

		protected class CCheck
		{
			public int no;

			public float minVal;

			public float maxVal;
		}

		private float allVal;

		private List<CCheck> checks = new List<CCheck>();

		public RatioRand()
		{
			allVal = 0f;
		}

		public bool Add(int no, float ratio)
		{
			if (ratio == 0f)
			{
				DebugLog("ランダム 追加登録個数が0");
				return false;
			}
			if (checks.Exists((CCheck i) => i.no == no))
			{
				DebugLog("ランダム 重複登録");
				return false;
			}
			CCheck cCheck = new CCheck();
			cCheck.no = no;
			cCheck.minVal = allVal;
			cCheck.maxVal = allVal + ratio;
			allVal += ratio;
			checks.Add(cCheck);
			return true;
		}

		public int Random()
		{
			if (IsEmpty())
			{
				return -999999;
			}
			float randVal = UnityEngine.Random.Range(0f, allVal);
			CCheck cCheck = checks.Find((CCheck x) => randVal >= x.minVal && randVal <= x.maxVal);
			if (cCheck == null)
			{
				return -999999;
			}
			return cCheck.no;
		}

		public bool IsEmpty()
		{
			return checks.Count == 0;
		}

		public void Clear()
		{
			allVal = 0f;
			checks.Clear();
		}
	}

	public class FloatBlend
	{
		private bool blend;

		private float min;

		private float max = 1f;

		private TimeProgressCtrl tpc = new TimeProgressCtrl();

		public bool Start(float _min, float _max, float _timeBlend = 0.15f)
		{
			tpc.SetProgressTime(_timeBlend);
			tpc.Start();
			min = _min;
			max = _max;
			blend = true;
			return true;
		}

		public bool Proc(ref float _ans)
		{
			if (!blend)
			{
				return false;
			}
			float num = tpc.Calculate();
			_ans = Mathf.Lerp(min, max, num);
			if (num >= 1f)
			{
				blend = false;
			}
			return true;
		}
	}

	public static void setCameraMoveFlag(CameraControl_Ver2 _ctrl, bool _bPlay)
	{
		if (!(_ctrl == null))
		{
			_ctrl.NoCtrlCondition = () => !_bPlay;
		}
	}

	public static bool IsCameraMoveFlag(CameraControl_Ver2 _ctrl)
	{
		if (_ctrl == null)
		{
			return false;
		}
		BaseCameraControl_Ver2.NoCtrlFunc noCtrlCondition = _ctrl.NoCtrlCondition;
		bool flag = true;
		if (noCtrlCondition != null)
		{
			flag = noCtrlCondition();
		}
		return !flag;
	}

	public static bool IsCameraActionFlag(CameraControl_Ver2 _ctrl)
	{
		if (_ctrl == null)
		{
			return false;
		}
		return _ctrl.isControlNow;
	}

	public static void setCameraBase(CameraControl_Ver2 _ctrl, Transform _transTarget)
	{
		if (!(_ctrl == null))
		{
			_ctrl.transBase.localPosition = _transTarget.localPosition;
			_ctrl.transBase.localRotation = _transTarget.localRotation;
			_ctrl.transBase.position = _transTarget.position;
			_ctrl.transBase.rotation = _transTarget.rotation;
		}
	}

	public static void CameraKeyCtrl(CameraControl_Ver2 _ctrl, CharFemale _Female)
	{
		if (_Female == null || _ctrl == null)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			GameObject gameObject = _Female.chaBody.objBone.transform.FindLoop("cf_J_Head");
			if (!(gameObject == null))
			{
				_ctrl.TargetPos = _ctrl.transBase.InverseTransformPoint(gameObject.transform.position);
			}
		}
		else if (Input.GetKeyDown(KeyCode.W))
		{
			GameObject gameObject2 = _Female.chaBody.objBone.transform.FindLoop("cf_J_Mune00");
			if (!(gameObject2 == null))
			{
				_ctrl.TargetPos = _ctrl.transBase.InverseTransformPoint(gameObject2.transform.position);
			}
		}
		else if (Input.GetKeyDown(KeyCode.E))
		{
			GameObject gameObject3 = _Female.chaBody.objBone.transform.FindLoop("cf_J_Kokan");
			if (!(gameObject3 == null))
			{
				_ctrl.TargetPos = _ctrl.transBase.InverseTransformPoint(gameObject3.transform.position);
			}
		}
	}

	public static void saveCamera(CameraControl_Ver2 _ctrl, string _strAssetPath, string _strfile)
	{
		if (!(_ctrl == null))
		{
			_ctrl.CameraDataSave(_strAssetPath, _strfile);
		}
	}

	public static void loadCamera(CameraControl_Ver2 _ctrl, string _assetbundleFolder, string _strfile, bool _isDirect = false)
	{
		if (!(_ctrl == null))
		{
			_ctrl.CameraDataLoad(_assetbundleFolder, _strfile, _isDirect);
		}
	}

	public static void loadResetCamera(CameraControl_Ver2 _ctrl, string _assetbundleFolder, string _strfile, bool _isDirect = false)
	{
		if (!(_ctrl == null))
		{
			_ctrl.CameraResetDataLoad(_assetbundleFolder, _strfile, _isDirect);
		}
	}

	public static void DebugLog(string _str, int _state = 0)
	{
	}

	public static void SetAllClothState(CharFemale _female, bool _isUpper, int _state, bool _isForce = false)
	{
		if (_female == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (_isUpper)
		{
			list.Add(0);
			list.Add(2);
			list.Add(4);
			list.Add(6);
		}
		else
		{
			list.Add(1);
			list.Add(3);
			list.Add(5);
			list.Add(7);
			list.Add(9);
		}
		foreach (int item in list)
		{
			if (_female.chaClothes.IsStateKind(item) && (_female.femaleStatusInfo.clothesState_[item] < _state || _isForce))
			{
				_female.femaleClothes.SetClothesState(item, (byte)_state);
			}
		}
	}

	public static int ValLoop(int valNow, int valMax)
	{
		return (valMax > 1) ? ((valNow % valMax + valMax) % valMax) : 0;
	}

	public static int ValLoopEX(int valNow, int valMin, int valMax)
	{
		return ValLoop(valNow - valMin, valMax - valMin) + valMin;
	}

	public static void GetListString(string text, out string[,] data)
	{
		string[] array = text.Split('\n');
		int num = array.Length;
		if (num != 0 && array[num - 1].Trim() == string.Empty)
		{
			num--;
		}
		string[] array2 = array[0].Split('\t');
		int num2 = array2.Length;
		data = new string[num, num2];
		for (int i = 0; i < num; i++)
		{
			string[] array3 = array[i].Split('\t');
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j] = array3[j].Replace("\r", string.Empty).Replace("\n", string.Empty);
				if (j >= num2)
				{
					break;
				}
				data[i, j] = array3[j];
			}
		}
	}

	public static int GetIntTryParse(string _text, int _init = 0)
	{
		int result = 0;
		if (int.TryParse(_text, out result))
		{
			return result;
		}
		return _init;
	}

	public static bool RangeOn<T>(T valNow, T valMin, T valMax) where T : IComparable
	{
		return valNow.CompareTo(valMax) <= 0 && valNow.CompareTo(valMin) >= 0;
	}

	public static bool RangeOff<T>(T valNow, T valMin, T valMax) where T : IComparable
	{
		return valNow.CompareTo(valMax) < 0 && valNow.CompareTo(valMin) > 0;
	}

	public static float lerpBeziereAppoint(Vector2 _vS, Vector2 _vE, Vector2 _vH, float _ft)
	{
		Vector2 vector = default(Vector2);
		vector.x = (4f * _vH.x - _vS.x - _vE.x) / 4f;
		vector.y = (4f * _vH.y - _vS.y - _vE.y) / 4f;
		float num = 1f - _ft;
		float num2 = Mathf.Pow(num, 2f);
		float num3 = 2f * num * _ft;
		float num4 = Mathf.Pow(_ft, 2f);
		Vector2 vector2 = default(Vector2);
		vector2.x = num2 * _vS.x + num3 * vector.x + num4 * _vE.x;
		vector2.y = num2 * _vS.y + num3 * vector.y + num4 * _vE.y;
		return vector2.y;
	}

	public static float lerpBeziere(float _fS, float _fE, Vector2 _vH, float _ft)
	{
		Vector2 vector = default(Vector2);
		vector.x = (4f * _vH.x - 1f) / 4f;
		vector.y = (4f * _vH.y - _fS - _fE) / 4f;
		Vector2 vector2 = new Vector2(0f, _fS);
		Vector2 vector3 = new Vector2(1f, _fE);
		float num = 1f - _ft;
		float num2 = Mathf.Pow(num, 2f);
		float num3 = 2f * num * _ft;
		float num4 = Mathf.Pow(_ft, 2f);
		Vector2 vector4 = default(Vector2);
		vector4.x = num2 * vector2.x + num3 * vector.x + num4 * vector3.x;
		vector4.y = num2 * vector2.y + num3 * vector.y + num4 * vector3.y;
		return vector4.y;
	}

	public static string LoadAllListText(string _assetbundleFolder, string _strLoadFile, List<string> _OmitFolderName = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath(_assetbundleFolder);
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assetBundleNameListFromPath[i]);
			fileNameWithoutExtension = YS_Assist.GetStringRight(fileNameWithoutExtension, 2);
			if (_OmitFolderName != null && _OmitFolderName.Contains(fileNameWithoutExtension))
			{
				continue;
			}
			string[] allAssetName = AssetBundleCheck.GetAllAssetName(assetBundleNameListFromPath[i], false);
			bool flag = false;
			for (int j = 0; j < allAssetName.Length; j++)
			{
				if (allAssetName[j].Compare(_strLoadFile, true))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugLog("[" + assetBundleNameListFromPath[i] + "][" + _strLoadFile + "]は見つかりません", 1);
			}
			else
			{
				TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(assetBundleNameListFromPath[i], _strLoadFile, false, string.Empty);
				AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
				if (!(textAsset == null))
				{
					stringBuilder.Append(textAsset.text);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static List<string> LoadAllListTextFromList(string _assetbundleFolder, string _strLoadFile, List<string> _OmitFolderName = null)
	{
		List<string> list = new List<string>();
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath(_assetbundleFolder);
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assetBundleNameListFromPath[i]);
			fileNameWithoutExtension = YS_Assist.GetStringRight(fileNameWithoutExtension, 2);
			if (_OmitFolderName != null && _OmitFolderName.Contains(fileNameWithoutExtension))
			{
				continue;
			}
			string[] allAssetName = AssetBundleCheck.GetAllAssetName(assetBundleNameListFromPath[i], false);
			bool flag = false;
			for (int j = 0; j < allAssetName.Length; j++)
			{
				if (allAssetName[j].Compare(_strLoadFile, true))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugLog("[" + assetBundleNameListFromPath[i] + "][" + _strLoadFile + "]は見つかりません", 1);
			}
			else
			{
				TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(assetBundleNameListFromPath[i], _strLoadFile, false, string.Empty);
				AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
				if (!(textAsset == null))
				{
					list.Add(textAsset.text);
				}
			}
		}
		return list;
	}

	public static List<ExcelData.Param> LoadExcelData(string _strAssetPath, string _strFileName, int sCell, int sRow, int eCell, int eRow, bool _isWarning = true)
	{
		if (!AssetBundleCheck.IsFile(_strAssetPath, _strFileName))
		{
			if (_isWarning)
			{
				DebugLog("excel : [" + _strAssetPath + "][" + _strFileName + "]は見つかりません", 1);
			}
			return null;
		}
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAsset(_strAssetPath, _strFileName, typeof(ExcelData));
		AssetBundleManager.UnloadAssetBundle(_strAssetPath);
		if (assetBundleLoadAssetOperation.IsEmpty())
		{
			if (_isWarning)
			{
				DebugLog("excel : [" + _strFileName + "]は[" + _strAssetPath + "]の中に入っていません", 1);
			}
			return null;
		}
		ExcelData asset = assetBundleLoadAssetOperation.GetAsset<ExcelData>();
		List<string> cell = asset.GetCell(sCell);
		List<string> row = asset.GetRow(sRow);
		return asset.Get(new ExcelData.Specify(eCell, eRow), new ExcelData.Specify(cell.Count, row.Count));
	}

	public static List<ExcelData.Param> LoadExcelDataAlFindlFile(string _strAssetPath, string _strFileName, int sCell, int sRow, int eCell, int eRow, List<string> _OmitFolderName = null, bool _isWarning = true)
	{
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath(_strAssetPath);
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assetBundleNameListFromPath[i]);
			fileNameWithoutExtension = YS_Assist.GetStringRight(fileNameWithoutExtension, 2);
			if (_OmitFolderName != null && _OmitFolderName.Contains(fileNameWithoutExtension))
			{
				continue;
			}
			string[] allAssetName = AssetBundleCheck.GetAllAssetName(assetBundleNameListFromPath[i], false);
			bool flag = false;
			for (int j = 0; j < allAssetName.Length; j++)
			{
				if (allAssetName[j].Compare(_strFileName, true))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugLog("[" + assetBundleNameListFromPath[i] + "][" + _strFileName + "]は見つかりません", 1);
			}
			else
			{
				List<ExcelData.Param> list = LoadExcelData(assetBundleNameListFromPath[i], _strFileName, sCell, sRow, eCell, eRow, _isWarning);
				if (list != null)
				{
					return list;
				}
			}
		}
		return null;
	}

	public static T LoadAllFolderInOneFile<T>(string _findFolder, string _strLoadFile, List<string> _OmitFolderName = null) where T : UnityEngine.Object
	{
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath(_findFolder);
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assetBundleNameListFromPath[i]);
			fileNameWithoutExtension = YS_Assist.GetStringRight(fileNameWithoutExtension, 2);
			if (_OmitFolderName != null && _OmitFolderName.Contains(fileNameWithoutExtension))
			{
				continue;
			}
			string[] allAssetName = AssetBundleCheck.GetAllAssetName(assetBundleNameListFromPath[i], false);
			bool flag = false;
			for (int j = 0; j < allAssetName.Length; j++)
			{
				if (allAssetName[j].Compare(_strLoadFile, true))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugLog("[" + assetBundleNameListFromPath[i] + "][" + _strLoadFile + "]は見つかりません", 1);
				continue;
			}
			T result = CommonLib.LoadAsset<T>(assetBundleNameListFromPath[i], _strLoadFile, false, string.Empty);
			AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
			return result;
		}
		return (T)null;
	}

	public static List<T> LoadAllFolder<T>(string _findFolder, string _strLoadFile, List<string> _OmitFolderName = null) where T : UnityEngine.Object
	{
		List<T> list = new List<T>();
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath(_findFolder);
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assetBundleNameListFromPath[i]);
			fileNameWithoutExtension = YS_Assist.GetStringRight(fileNameWithoutExtension, 2);
			if (_OmitFolderName != null && _OmitFolderName.Contains(fileNameWithoutExtension))
			{
				continue;
			}
			string[] allAssetName = AssetBundleCheck.GetAllAssetName(assetBundleNameListFromPath[i], false);
			bool flag = false;
			for (int j = 0; j < allAssetName.Length; j++)
			{
				if (allAssetName[j].Compare(_strLoadFile, true))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugLog("[" + assetBundleNameListFromPath[i] + "][" + _strLoadFile + "]は見つかりません", 1);
			}
			else
			{
				T val = CommonLib.LoadAsset<T>(assetBundleNameListFromPath[i], _strLoadFile, false, string.Empty);
				AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
				if ((bool)val)
				{
					list.Add(val);
				}
			}
		}
		return list;
	}

	public static bool CheckFlagsArray(bool[] flags, int _check = 0)
	{
		if (flags.Length == 0)
		{
			return false;
		}
		bool flag = _check == 0;
		foreach (bool flag2 in flags)
		{
			if ((_check != 0) ? flag2 : (!flag2))
			{
				return !flag;
			}
		}
		return flag;
	}
}
