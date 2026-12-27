using System.Collections.Generic;
using System.IO;
using System.Text;
using IllusionUtility.GetUtility;
using UnityEngine;

public class CameraControl_Ver2 : BaseCameraControl_Ver2
{
	public class VisibleObject
	{
		public string nameCollider;

		public float delay;

		public bool isVisible = true;

		public List<GameObject> listObj = new List<GameObject>();
	}

	private bool isConfigVanish = true;

	private Renderer targetRender;

	private List<VisibleObject> lstMapVanish = new List<VisibleObject>();

	private List<Collider> listCollider = new List<Collider>();

	public bool isOutsideTargetTex { get; set; }

	public bool isCursorLock { get; set; }

	public bool isConfigTargetTex { get; set; }

	public bool ConfigVanish
	{
		get
		{
			return isConfigVanish;
		}
		set
		{
			if (isConfigVanish != value)
			{
				isConfigVanish = value;
				visibleFroceVanish(true);
			}
		}
	}

	public Transform targetTex { get; private set; }

	protected new void Start()
	{
		base.Start();
		targetTex = base.transform.Find("CameraTarget");
		if ((bool)targetTex)
		{
			targetTex.localScale = Vector3.one * 0.01f;
			targetRender = targetTex.GetComponent<Renderer>();
		}
		isOutsideTargetTex = true;
		isConfigTargetTex = true;
		isConfigVanish = true;
		isCursorLock = true;
		viewCollider = base.gameObject.AddComponent<CapsuleCollider>();
		viewCollider.radius = 0.05f;
		viewCollider.isTrigger = true;
		viewCollider.direction = 2;
		Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
		rigidbody.useGravity = false;
		rigidbody.isKinematic = true;
		isInit = true;
		listCollider.Clear();
	}

	protected new void LateUpdate()
	{
		base.LateUpdate();
		if ((bool)targetTex)
		{
			if (transBase != null)
			{
				targetTex.position = transBase.TransformPoint(CamDat.Pos);
			}
			else
			{
				targetTex.position = CamDat.Pos;
			}
			Vector3 position = base.transform.position;
			position.y = targetTex.position.y;
			targetTex.transform.LookAt(position);
			targetTex.Rotate(new Vector3(90f, 0f, 0f));
			if ((bool)targetRender)
			{
				targetRender.enabled = base.isControlNow & isOutsideTargetTex & isConfigTargetTex;
			}
			if (Singleton<GameCursor>.IsInstance() && isCursorLock)
			{
				Singleton<GameCursor>.Instance.SetCursorLock(base.isControlNow & isOutsideTargetTex & isConfigTargetTex);
			}
		}
	}

	protected void OnTriggerEnter(Collider other)
	{
		Collider collider = listCollider.Find((Collider x) => other.name == x.name);
		if (collider == null)
		{
			listCollider.Add(other);
		}
	}

	protected void OnTriggerStay(Collider other)
	{
		Collider collider = listCollider.Find((Collider x) => other.name == x.name);
		if (collider == null)
		{
			listCollider.Add(other);
		}
	}

	protected void OnTriggerExit(Collider other)
	{
		listCollider.Clear();
	}

	public void autoCamera(float _fSpeed)
	{
		CamDat.Rot.y = (CamDat.Rot.y + _fSpeed * Time.deltaTime) % 360f;
	}

	public void CameraDataSave(string _strCreateAssetPath, string _strFile)
	{
		FileData fileData = new FileData(string.Empty);
		string text = fileData.Create(_strCreateAssetPath) + _strFile + ".txt";
		Debug.Log(text);
		using (StreamWriter streamWriter = new StreamWriter(text, false, Encoding.GetEncoding("UTF-8")))
		{
			streamWriter.Write(CamDat.Pos.x);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Pos.y);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Pos.z);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Dir.x);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Dir.y);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Dir.z);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Rot.x);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Rot.y);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Rot.z);
			streamWriter.Write('\n');
			streamWriter.Write(CamDat.Fov);
			streamWriter.Write('\n');
		}
	}

	public bool CameraDataLoad(string _assetbundleFolder, string _strFile, bool _isDirect = false)
	{
		string text = string.Empty;
		if (!_isDirect)
		{
			text = GlobalMethod.LoadAllListText(_assetbundleFolder, _strFile);
		}
		else
		{
			TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(_assetbundleFolder, _strFile, false, string.Empty);
			AssetBundleManager.UnloadAssetBundle(_assetbundleFolder);
			if ((bool)textAsset)
			{
				text = textAsset.text;
			}
		}
		if (text == string.Empty)
		{
			GlobalMethod.DebugLog("cameraファイル読み込めません", 1);
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		CamDat.Pos.x = float.Parse(data[0, 0]);
		CamDat.Pos.y = float.Parse(data[1, 0]);
		CamDat.Pos.z = float.Parse(data[2, 0]);
		CamDat.Dir.x = float.Parse(data[3, 0]);
		CamDat.Dir.y = float.Parse(data[4, 0]);
		CamDat.Dir.z = float.Parse(data[5, 0]);
		CamDat.Rot.x = float.Parse(data[6, 0]);
		CamDat.Rot.y = float.Parse(data[7, 0]);
		CamDat.Rot.z = float.Parse(data[8, 0]);
		CamDat.Fov = float.Parse(data[9, 0]);
		if (base.thisCmaera != null)
		{
			base.thisCmaera.fieldOfView = CamDat.Fov;
		}
		CamReset.Copy(CamDat, Quaternion.identity);
		if (!isInit)
		{
			isInit = true;
		}
		return true;
	}

	public bool CameraResetDataLoad(string _assetbundleFolder, string _strFile, bool _isDirect = false)
	{
		string text = string.Empty;
		if (!_isDirect)
		{
			text = GlobalMethod.LoadAllListText(_assetbundleFolder, _strFile);
		}
		else
		{
			TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(_assetbundleFolder, _strFile, false, string.Empty);
			AssetBundleManager.UnloadAssetBundle(_assetbundleFolder);
			if ((bool)textAsset)
			{
				text = textAsset.text;
			}
		}
		if (text == string.Empty)
		{
			GlobalMethod.DebugLog("cameraファイル読み込めません", 1);
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		CameraData copy = new CameraData
		{
			Pos = 
			{
				x = float.Parse(data[0, 0]),
				y = float.Parse(data[1, 0]),
				z = float.Parse(data[2, 0])
			},
			Dir = 
			{
				x = float.Parse(data[3, 0]),
				y = float.Parse(data[4, 0]),
				z = float.Parse(data[5, 0])
			},
			Rot = 
			{
				x = float.Parse(data[6, 0]),
				y = float.Parse(data[7, 0]),
				z = float.Parse(data[8, 0])
			},
			Fov = float.Parse(data[9, 0])
		};
		CamReset.Copy(copy, Quaternion.identity);
		return true;
	}

	public bool loadVanish(string _assetbundleFolder, string _strMap, GameObject _objMap)
	{
		lstMapVanish.Clear();
		if (_objMap == null)
		{
			return false;
		}
		string text = GlobalMethod.LoadAllListText(_assetbundleFolder, _strMap);
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			VisibleObject visibleObject = new VisibleObject();
			visibleObject.nameCollider = data[i, 0];
			for (int j = 1; j < length2; j++)
			{
				string text2 = data[i, j];
				if (text2 == string.Empty)
				{
					break;
				}
				GameObject gameObject = _objMap.transform.FindLoop(text2);
				if (!(gameObject == null))
				{
					visibleObject.listObj.Add(gameObject);
				}
			}
			lstMapVanish.Add(visibleObject);
		}
		return true;
	}

	public void visibleFroceVanish(bool _visible)
	{
		foreach (VisibleObject item in lstMapVanish)
		{
			foreach (GameObject item2 in item.listObj)
			{
				item2.SetActive(_visible);
			}
			item.isVisible = _visible;
			item.delay = ((!_visible) ? 0f : 0.3f);
		}
	}

	private void visibleFroceVanish(VisibleObject _obj, bool _visible)
	{
		if (_obj != null && _obj.listObj != null)
		{
			for (int i = 0; i < _obj.listObj.Count; i++)
			{
				_obj.listObj[i].SetActive(_visible);
			}
			_obj.delay = ((!_visible) ? 0f : 0.3f);
			_obj.isVisible = _visible;
		}
	}

	private bool VanishProc()
	{
		if (!isConfigVanish)
		{
			return false;
		}
		int i;
		for (i = 0; i < lstMapVanish.Count; i++)
		{
			Collider collider = listCollider.Find((Collider x) => lstMapVanish[i].nameCollider == x.name);
			if (collider == null)
			{
				VanishDelayVisible(lstMapVanish[i]);
			}
			else if (lstMapVanish[i].isVisible)
			{
				visibleFroceVanish(lstMapVanish[i], false);
			}
		}
		return true;
	}

	private bool VanishDelayVisible(VisibleObject _visible)
	{
		if (_visible.isVisible)
		{
			return false;
		}
		_visible.delay += Time.deltaTime;
		if (_visible.delay >= 0.3f)
		{
			visibleFroceVanish(_visible, true);
		}
		return true;
	}
}
