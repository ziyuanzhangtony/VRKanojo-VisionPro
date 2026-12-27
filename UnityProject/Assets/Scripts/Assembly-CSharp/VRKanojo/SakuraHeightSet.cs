using UnityEngine;

namespace VRKanojo
{
	public class SakuraHeightSet : MonoBehaviour
	{
		[Header("Rotation")]
		public bool roteFlag;

		public bool roteAddFlag;

		public bool roteYOnly;

		public float rotX;

		public float rotY;

		public float rotZ;

		[Header("Scale")]
		[Space(5f)]
		public bool scaleFlag = true;

		public float scaleX = 1f;

		public float scaleY = 1f;

		public float scaleZ = 1f;

		[Space(5f)]
		[Header("Pos")]
		public bool posFlag;

		public float posX = 1f;

		public float posY = 1f;

		public float posZ = 1f;

		private bool forceReset;

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.X))
			{
				forceReset = !forceReset;
			}
		}

		private void LateUpdate()
		{
			if (!forceReset)
			{
				if (scaleFlag)
				{
					base.transform.localScale = new Vector3(scaleX, scaleY, scaleZ);
				}
				if (posFlag)
				{
					base.transform.localPosition = new Vector3(posX, posY, posZ);
				}
			}
		}

		public void SetRote(bool flag_, bool roteAddFlag_, float rx_, float ry_, float rz_)
		{
			roteFlag = flag_;
			roteAddFlag = roteAddFlag_;
			rotX = rx_;
			rotY = ry_;
			rotZ = rz_;
		}
	}
}
