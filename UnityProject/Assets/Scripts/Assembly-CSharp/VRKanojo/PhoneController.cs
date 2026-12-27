using System.IO;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class PhoneController : MonoBehaviour
	{
		[Header("---Right Hand OBJ--------------")]
		[SerializeField]
		private Transform RightHand_;

		[SerializeField]
		[Header("---Phone OBJ--------------")]
		private GameObject _Phone;

		[SerializeField]
		private Camera _PhoneCamera;

		[SerializeField]
		private AudioSource _CameraShutter;

		[SerializeField]
		private Material _DisplayBlack;

		private float _DisplayBlackAlpha;

		[SerializeField]
		private bool capFlag;

		private int capCnt;

		private void Start()
		{
			SetMatrialAlphaChange(_DisplayBlackAlpha);
			SetPhoneONOFF(GlobalVRKanojo.phoneCameraFlag_);
		}

		private void Update()
		{
			if (VK_Input.OnOffPhone())
			{
				GlobalVRKanojo.handPoseId = 0;
				GlobalVRKanojo.phoneCameraFlag_ = !GlobalVRKanojo.phoneCameraFlag_;
				SetPhoneONOFF(GlobalVRKanojo.phoneCameraFlag_);
				if (GlobalVRKanojo.phoneCameraFlag_)
				{
					GlobalVRKanojo.handPoseId = 4;
				}
			}
			if (!GlobalVRKanojo.phoneCameraFlag_)
			{
				return;
			}
			if (Manager.Config.IntputData.controlType == 0)
			{
				SetPhonePos(VR_Manager.PhoneTarget.position);
				SetPhoneRot(VR_Manager.PhoneTarget.rotation);
			}
			else
			{
				SetPhonePos(RightHand_.position);
				SetPhoneRot(RightHand_.rotation);
			}
			if (0f < _DisplayBlackAlpha)
			{
				_DisplayBlackAlpha -= 0.2f;
				if (_DisplayBlackAlpha < 0f)
				{
					_DisplayBlackAlpha = 0f;
				}
				SetMatrialAlphaChange(_DisplayBlackAlpha);
			}
			float num = VK_Input.PhoneCameraScaleChange(2f);
			if (num != 0f)
			{
				ChangeCameraFOV(0f - num);
			}
			if (!VK_Input.GetRightTrigger() && VK_Input.DecisionDown)
			{
				ShutterOn();
			}
		}

		public void PhotoShotSave(Texture2D tex)
		{
			if (capFlag)
			{
				string text = Singleton<Game>.Instance.CheckDateTime();
				string path = UserData.Create("PhotoPictures") + text + "_" + capCnt.ToString("0000") + ".jpg";
				byte[] bytes = tex.EncodeToJPG();
				File.WriteAllBytes(path, bytes);
				capCnt++;
			}
		}

		public void SetPhoneONOFF(bool flag)
		{
			_Phone.SetActive(flag);
		}

		public void SetPhonePos(Vector3 pos_)
		{
			_Phone.transform.position = pos_;
		}

		public void SetPhoneRot(Quaternion rot_)
		{
			_Phone.transform.rotation = rot_;
		}

		public void SetPhoneRot(Vector3 rot_)
		{
			_Phone.transform.eulerAngles = rot_;
		}

		public void ShutterOn()
		{
			_DisplayBlackAlpha = 1f;
			SetMatrialAlphaChange(_DisplayBlackAlpha);
			if ((bool)_CameraShutter)
			{
				_CameraShutter.Play();
			}
			RenderTexture targetTexture = _PhoneCamera.targetTexture;
			int width = _PhoneCamera.targetTexture.width;
			int height = _PhoneCamera.targetTexture.height;
			RenderTexture renderTexture = new RenderTexture(width, height, 24);
			renderTexture.antiAliasing = 8;
			_PhoneCamera.targetTexture = renderTexture;
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, false);
			_PhoneCamera.Render();
			RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
			RenderTexture.active = null;
			Object.Destroy(renderTexture);
			PhotoShotSave(texture2D);
			_PhoneCamera.targetTexture = targetTexture;
		}

		public void ChangeCameraFOV(float value)
		{
			_PhoneCamera.fieldOfView += value;
			if (80f < _PhoneCamera.fieldOfView)
			{
				_PhoneCamera.fieldOfView = 80f;
			}
			if (_PhoneCamera.fieldOfView < 15f)
			{
				_PhoneCamera.fieldOfView = 15f;
			}
		}

		public void SetMatrialAlphaChange(float alpha)
		{
			Color black = Color.black;
			black.a = alpha;
			if ((bool)_DisplayBlack)
			{
				_DisplayBlack.color = black;
			}
		}

		public void PhotoBookOpenClose()
		{
		}

		public void PhotoBookAfterClose()
		{
		}
	}
}
