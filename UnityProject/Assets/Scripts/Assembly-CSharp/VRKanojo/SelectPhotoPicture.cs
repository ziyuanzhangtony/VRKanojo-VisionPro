using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo
{
	public class SelectPhotoPicture : MonoBehaviour
	{
		[SerializeField]
		private RawImage RawImage_;

		private string fileName;

		private GameObject selectPhotoObj;

		private Transform parentTrans;

		public string FileName
		{
			get
			{
				return fileName;
			}
			set
			{
				fileName = value;
			}
		}

		public GameObject SelectPhotoObj
		{
			get
			{
				return selectPhotoObj;
			}
			set
			{
				selectPhotoObj = value;
			}
		}

		public Transform ParentTrans
		{
			get
			{
				return parentTrans;
			}
			set
			{
				parentTrans = value;
			}
		}

		public void SelectPhotoPic()
		{
			if (Manager.Config.IntputData.controlType != 0 || 1 == 0)
			{
				GameObject gameObject = Object.Instantiate(selectPhotoObj);
				gameObject.transform.SetParent(parentTrans);
				gameObject.transform.localPosition = new Vector3(0f, 0.15f, 0.2f);
				MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
				component.material.SetTexture("_MainTex", RawImage_.texture);
			}
		}
	}
}
