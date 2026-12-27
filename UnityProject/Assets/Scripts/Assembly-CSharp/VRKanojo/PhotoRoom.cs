using System.Collections;
using System.Collections.Generic;
using System.IO;
using ADVSystem;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VRKanojo
{
	public class PhotoRoom : VK_SceneBase
	{
		[SerializeField]
		[Header("---Init Position--------------")]
		private Transform cameraInitPos;

		[Header("---Photo Init Position--------------")]
		[SerializeField]
		private RectTransform[] photoInitPos;

		[SerializeField]
		private GameObject photoOBJ_;

		[SerializeField]
		private GameObject selectPhotoOBJ_;

		[SerializeField]
		private Transform canvasTrans_;

		[SerializeField]
		private Transform selectCanvasTrans_;

		[SerializeField]
		[Header("---Next Prev Button--------------")]
		private Button PrevButton_;

		[SerializeField]
		private Button NextButton_;

		private int nowPageNo_;

		private int maxPage_;

		private int pagePhotoMax_ = 8;

		private Dictionary<int, string> photosDict = new Dictionary<int, string>();

		private Dictionary<int, GameObject> photoObjDict = new Dictionary<int, GameObject>();

		private new void Start()
		{
			base.Start();
			Singleton<Manager.Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
			Singleton<Manager.Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation);
			photosDict.Clear();
			string path = UserData.Create("PhotoPictures");
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			FileInfo[] files = directoryInfo.GetFiles("*.png");
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				photosDict[photosDict.Count] = fileInfo.FullName;
			}
			files = directoryInfo.GetFiles("*.jpg");
			FileInfo[] array2 = files;
			foreach (FileInfo fileInfo2 in array2)
			{
				photosDict[photosDict.Count] = fileInfo2.FullName;
			}
			if (0 < photosDict.Count)
			{
				int num = photosDict.Count % pagePhotoMax_;
				maxPage_ = photosDict.Count / pagePhotoMax_;
				if (0 < num)
				{
					maxPage_++;
				}
			}
			InitPhotoAlbum(0);
			CommandHelper.Instance.StartCoroutine(StartBGM());
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_release", 0.5f);
			}
			if (null != OVRInspector.instance.ModeEndButton_)
			{
				OVRInspector.instance.ModeEndButton_.onClick.AddListener(() =>
				{
					OnGoToTitle();
				});
			}
			FadeIn(false);
		}

		private IEnumerator StartBGM()
		{
			yield return new WaitForSeconds(1f);
			Singleton<Manager.Sound>.Instance.PlayBGM();
		}

		private void InitPhotoAlbum(int pageNo_)
		{
			PrevButton_.interactable = 0 < pageNo_;
			NextButton_.interactable = pageNo_ < maxPage_ - 1;
			for (int i = 0; i < photoObjDict.Count; i++)
			{
				Object.Destroy(photoObjDict[i]);
			}
			photoObjDict.Clear();
			int num = 0;
			if (0 >= photosDict.Count)
			{
				return;
			}
			int num2 = pageNo_ * pagePhotoMax_;
			int num3 = num2 + pagePhotoMax_;
			if (photosDict.Count <= num3)
			{
				num3 = photosDict.Count;
			}
			for (int j = num2; j < num3; j++)
			{
				if (pagePhotoMax_ <= num)
				{
					break;
				}
				Texture2D texture2D = new Texture2D(0, 0);
				texture2D.LoadImage(ReadPngFile(photosDict[j]));
				photoObjDict[num] = Object.Instantiate(photoOBJ_);
				photoObjDict[num].name = num.ToString();
				photoObjDict[num].GetComponent<RawImage>().texture = texture2D;
				photoObjDict[num].transform.SetParent(canvasTrans_);
				RectTransform component = photoObjDict[num].GetComponent<RectTransform>();
				component.localScale = photoInitPos[num].localScale;
				component.localRotation = photoInitPos[num].localRotation;
				component.localPosition = photoInitPos[num].localPosition;
				SelectPhotoPicture component2 = photoObjDict[num].GetComponent<SelectPhotoPicture>();
				component2.FileName = photosDict[j];
				component2.SelectPhotoObj = selectPhotoOBJ_;
				component2.ParentTrans = selectCanvasTrans_;
				num++;
			}
		}

		private byte[] ReadPngFile(string path)
		{
			FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(input);
			byte[] result = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
			binaryReader.Close();
			return result;
		}

		public void OnGoToTitle()
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				OVRInspector.instance.Hide();
				Singleton<Manager.Sound>.Instance.StopBGM(2f);
				StartCoroutine(ActivateButton("Title"));
			}
		}

		private IEnumerator ActivateButton(string sceneName)
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
				SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
			}
		}

		public void OnPrev()
		{
			nowPageNo_--;
			if (nowPageNo_ <= 0)
			{
				nowPageNo_ = 0;
			}
			InitPhotoAlbum(nowPageNo_);
		}

		public void OnNext()
		{
			nowPageNo_++;
			if (maxPage_ <= nowPageNo_)
			{
				nowPageNo_ = maxPage_ - 1;
			}
			InitPhotoAlbum(nowPageNo_);
		}

		private void OnDestroy()
		{
			if (Singleton<Voice>.IsInstance())
			{
				Singleton<Voice>.Instance.StopAll();
			}
			if (Singleton<Map>.IsInstance())
			{
				Singleton<Map>.Instance.ReleaseMap();
			}
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			}
			if (null != OVRInspector.instance.ModeEndButton_)
			{
				OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
				{
					OnGoToTitle();
				});
			}
		}
	}
}
