using Manager;
using UnityEngine;
using UnityEngine.XR;

namespace VRKanojo
{
	public class VRKanojoSenpuukiController : MonoBehaviour
	{
		public bool sennpuukiFlag = true;

		[SerializeField]
		private Transform senpuukiRoot_;

		private Vector3 eulerAngles;

		private bool initFemale;

		private ClothControl ClothControl_;

		private void Update()
		{
			if (!sennpuukiFlag)
			{
				return;
			}
			if (!initFemale && null != Singleton<Character>.Instance)
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if ((bool)female)
				{
					if (null != female.chaBody.objClothes[1] && (bool)female.chaBody.objClothes[1].GetComponent<ClothControl>())
					{
						ClothControl_ = female.chaBody.objClothes[1].GetComponent<ClothControl>();
					}
					initFemale = true;
				}
			}
			eulerAngles = InputTracking.GetLocalRotation(XRNode.Head).eulerAngles;
			eulerAngles.x = MathfEx.WrapAngle(eulerAngles.x);
			eulerAngles.y = MathfEx.WrapAngle(eulerAngles.y);
			senpuukiRoot_.localEulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, 0f);
			if (null != ClothControl_)
			{
				if (-20f < eulerAngles.y && eulerAngles.y < 20f && -10f < eulerAngles.x && eulerAngles.x < 10f)
				{
					float z = Mathf.Lerp(-15f, 10f, Mathf.Sin(180f * Mathf.InverseLerp(-20f, 20f, eulerAngles.y)));
					float f = eulerAngles.x / 20f;
					float y = Mathf.Cos(f) * 5f;
					ClothControl_.Cloth_.externalAcceleration = new Vector3(0f, y, z);
				}
				else
				{
					ClothControl_.Cloth_.externalAcceleration = new Vector3(0f, 10f, -15f);
				}
			}
		}
	}
}
