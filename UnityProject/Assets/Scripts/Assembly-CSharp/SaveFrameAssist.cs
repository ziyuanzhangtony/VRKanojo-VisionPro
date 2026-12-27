using IllusionUtility.GetUtility;
using UnityEngine;

public class SaveFrameAssist
{
	private FolderAssist dirFrameBack = new FolderAssist();

	private FolderAssist dirFrameFront = new FolderAssist();

	private string lastFrameBackName = string.Empty;

	private string lastFrameFrontName = string.Empty;

	public bool CreateSaveFrameToHierarchy(Transform parent = null)
	{
		GameObject gameObject = null;
		GameObject[] array = GameObject.FindGameObjectsWithTag("SpriteTop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.name == "SaveFrame")
			{
				gameObject = gameObject2;
			}
		}
		if ((bool)gameObject)
		{
			return true;
		}
		gameObject = new GameObject("SaveFrame");
		if ((bool)parent)
		{
			gameObject.transform.parent = parent;
		}
		gameObject.tag = "SpriteTop";
		string[] array3 = new string[2] { "BackSpCam", "FrontSpCam" };
		int[] array4 = new int[2]
		{
			LayerMask.NameToLayer("BackSp"),
			LayerMask.NameToLayer("FrontSp")
		};
		string[] array5 = new string[2]
		{
			string.Empty,
			string.Empty
		};
		int[] array6 = new int[2] { -2, 2 };
		CameraClearFlags[] array7 = new CameraClearFlags[2]
		{
			CameraClearFlags.Depth,
			CameraClearFlags.Depth
		};
		bool[] array8 = new bool[2] { true, true };
		Camera[] array9 = new Camera[2];
		for (int j = 0; j < array3.Length; j++)
		{
			GameObject gameObject3 = null;
			if (string.Empty != array5[j])
			{
				gameObject3 = GameObject.FindGameObjectWithTag(array5[j]);
			}
			if (null == gameObject3)
			{
				gameObject3 = new GameObject(array3[j]);
			}
			gameObject3.transform.parent = gameObject.transform;
			gameObject3.layer = array4[j];
			if (string.Empty != array5[j])
			{
				gameObject3.tag = array5[j];
			}
			array9[j] = gameObject3.GetComponent<Camera>();
			if (null == array9[j])
			{
				array9[j] = gameObject3.AddComponent<Camera>();
			}
			array9[j].cullingMask = 1 << array4[j];
			array9[j].clearFlags = array7[j];
			array9[j].backgroundColor = new Color(0f, 0f, 0f, 1f);
			array9[j].orthographic = true;
			array9[j].orthographicSize = 1f;
			array9[j].nearClipPlane = -10f;
			array9[j].farClipPlane = 10f;
			array9[j].depth = array6[j];
			array9[j].enabled = array8[j];
		}
		string[] array10 = new string[2] { "BackSp", "FrontSp" };
		string[] array11 = new string[2] { "spback", "spfront" };
		Vector2[] array12 = new Vector2[2]
		{
			new Vector2(376f, 0f),
			new Vector2(376f, 0f)
		};
		byte[] array13 = new byte[2] { 1, 1 };
		for (int k = 0; k < array10.Length; k++)
		{
			GameObject gameObject4 = new GameObject(array10[k]);
			gameObject4.transform.parent = gameObject.transform;
			SpRoot spRoot = gameObject4.AddComponent<SpRoot>();
			spRoot.renderCamera = array9[k];
			spRoot.baseScreenWidth = 1280f;
			spRoot.baseScreenHeight = 720f;
			GameObject gameObject5 = new GameObject(array11[k]);
			gameObject5.layer = array4[k];
			gameObject5.transform.parent = gameObject4.transform;
			gameObject5.AddComponent<SpriteRenderer>();
			SpCalc spCalc = gameObject5.AddComponent<SpCalc>();
			spCalc.Pos = array12[k];
			spCalc.CorrectX = array13[k];
			spCalc.CorrectY = array13[k];
		}
		ChangeSaveFrameBack(1);
		ChangeSaveFrameFront(1);
		UpdateCalc();
		ShowSaveFrameBack(false);
		ShowSaveFrameFront(false);
		return true;
	}

	public void UpdateCalc()
	{
		GameObject gameObject = null;
		GameObject[] array = GameObject.FindGameObjectsWithTag("SpriteTop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.name == "SaveFrame")
			{
				gameObject = gameObject2;
			}
		}
		if (!(null == gameObject))
		{
			string[] array3 = new string[2] { "spback", "spfront" };
			for (int j = 0; j < array3.Length; j++)
			{
				GameObject gameObject3 = gameObject.transform.FindLoop(array3[j]);
				SpCalc component = gameObject3.GetComponent<SpCalc>();
				component.Calc();
			}
		}
	}

	public bool ChangeSaveFrameBackSprite(Sprite changeSp)
	{
		GameObject gameObject = null;
		GameObject[] array = GameObject.FindGameObjectsWithTag("SpriteTop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.name == "SaveFrame")
			{
				gameObject = gameObject2;
			}
		}
		if (null == gameObject)
		{
			return false;
		}
		GameObject gameObject3 = gameObject.transform.FindLoop("spback");
		if (null == gameObject3)
		{
			return false;
		}
		SpriteRenderer spriteRenderer = gameObject3.GetComponent<SpriteRenderer>();
		if (null == spriteRenderer)
		{
			spriteRenderer = gameObject3.AddComponent<SpriteRenderer>();
		}
		if ((bool)spriteRenderer.sprite)
		{
			Object.Destroy(spriteRenderer.sprite);
		}
		if ((bool)spriteRenderer.sprite)
		{
			if ((bool)spriteRenderer.sprite.texture)
			{
				Object.Destroy(spriteRenderer.sprite.texture);
			}
			Object.Destroy(spriteRenderer.sprite);
		}
		spriteRenderer.sprite = changeSp;
		return true;
	}

	public bool ChangeSaveFrameBack(byte changeNo, bool listUpdate = true)
	{
		string folder = UserData.Path + "CardFrame/Back";
		if (listUpdate)
		{
			dirFrameBack.lstFile.Clear();
			dirFrameBack.CreateFolderInfo(folder, "*.png");
		}
		int fileCount = dirFrameBack.GetFileCount();
		if (fileCount == 0)
		{
			return false;
		}
		int num = dirFrameBack.GetIndexFromFileName(lastFrameBackName);
		if (num == -1)
		{
			num = 0;
		}
		else
		{
			switch (changeNo)
			{
			case 0:
				num = (num + 1) % fileCount;
				break;
			case 1:
				num = (num + fileCount - 1) % fileCount;
				break;
			}
		}
		Sprite changeSp = PngAssist.LoadSpriteFromFile(dirFrameBack.lstFile[num].FullPath, 528, 720, new Vector2(0f, 0f));
		ChangeSaveFrameBackSprite(changeSp);
		lastFrameBackName = dirFrameBack.lstFile[num].FileName;
		return true;
	}

	public bool ChangeSaveFrameFrontSprite(Sprite changeSp)
	{
		GameObject gameObject = null;
		GameObject[] array = GameObject.FindGameObjectsWithTag("SpriteTop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.name == "SaveFrame")
			{
				gameObject = gameObject2;
			}
		}
		if (null == gameObject)
		{
			return false;
		}
		GameObject gameObject3 = gameObject.transform.FindLoop("spfront");
		if (null == gameObject3)
		{
			return false;
		}
		SpriteRenderer spriteRenderer = gameObject3.GetComponent<SpriteRenderer>();
		if (null == spriteRenderer)
		{
			spriteRenderer = gameObject3.AddComponent<SpriteRenderer>();
		}
		if ((bool)spriteRenderer.sprite)
		{
			Object.Destroy(spriteRenderer.sprite);
		}
		if ((bool)spriteRenderer.sprite)
		{
			if ((bool)spriteRenderer.sprite.texture)
			{
				Object.Destroy(spriteRenderer.sprite.texture);
			}
			Object.Destroy(spriteRenderer.sprite);
		}
		spriteRenderer.sprite = changeSp;
		return true;
	}

	public bool ChangeSaveFrameFront(byte changeNo, bool listUpdate = true)
	{
		string folder = UserData.Path + "CardFrame/Front";
		if (listUpdate)
		{
			dirFrameFront.lstFile.Clear();
			dirFrameFront.CreateFolderInfo(folder, "*.png");
		}
		int fileCount = dirFrameFront.GetFileCount();
		if (fileCount == 0)
		{
			return false;
		}
		int num = dirFrameFront.GetIndexFromFileName(lastFrameFrontName);
		if (num == -1)
		{
			num = 0;
		}
		else
		{
			switch (changeNo)
			{
			case 0:
				num = (num + 1) % fileCount;
				break;
			case 1:
				num = (num + fileCount - 1) % fileCount;
				break;
			}
		}
		Sprite changeSp = PngAssist.LoadSpriteFromFile(dirFrameFront.lstFile[num].FullPath, 528, 720, new Vector2(0f, 0f));
		ChangeSaveFrameFrontSprite(changeSp);
		lastFrameFrontName = dirFrameFront.lstFile[num].FileName;
		return true;
	}

	public bool ShowSaveFrameBack(bool visible = true)
	{
		GameObject gameObject = null;
		GameObject[] array = GameObject.FindGameObjectsWithTag("SpriteTop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.name == "SaveFrame")
			{
				gameObject = gameObject2;
			}
		}
		if (null == gameObject)
		{
			return false;
		}
		GameObject gameObject3 = gameObject.transform.FindLoop("spback");
		if (null == gameObject3)
		{
			return false;
		}
		if (gameObject3.activeSelf != visible)
		{
			gameObject3.SetActive(visible);
		}
		return true;
	}

	public bool ShowSaveFrameFront(bool visible = true)
	{
		GameObject gameObject = null;
		GameObject[] array = GameObject.FindGameObjectsWithTag("SpriteTop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.name == "SaveFrame")
			{
				gameObject = gameObject2;
			}
		}
		if (null == gameObject)
		{
			return false;
		}
		GameObject gameObject3 = gameObject.transform.FindLoop("spfront");
		if (null == gameObject3)
		{
			return false;
		}
		if (gameObject3.activeSelf != visible)
		{
			gameObject3.SetActive(visible);
		}
		return true;
	}
}
