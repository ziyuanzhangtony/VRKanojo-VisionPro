using UnityEngine;

namespace VRKanojo
{
	public class DressMoveGlobal : MonoBehaviour
	{
		public enum DRESSBOXSTATE
		{
			Close = 0,
			CloseNow = 1,
			OpenNow = 2,
			Open = 3
		}

		public float DressBoxMove_;

		public DRESSBOXSTATE DressBoxState_;

		private void Update()
		{
			float z = Mathf.Lerp(0f, 0.385f, DressBoxMove_);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, z);
		}
	}
}
