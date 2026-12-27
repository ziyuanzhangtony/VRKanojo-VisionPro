using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRKanojo
{
	public class ElectricFanController : MonoBehaviour
	{
		[SerializeField]
		private Transform fanSkirtTaregetFrom_;

		[SerializeField]
		private Transform fanSkirtTaregetTo_;

		[SerializeField]
		private Transform moveFan_;

		private float moveValue_;

		private float moveAddValue_;

		private bool skirtGo_;

		public void OnFan(bool flag_)
		{
			if (CheckDo())
			{
				if (flag_)
				{
					GlobalVRKanojo.isDoFan_ = true;
				}
				else
				{
					GlobalVRKanojo.isDoFan_ = false;
				}
			}
		}

		private bool CheckDo()
		{
			bool flag = false;
			if (!(flag | SceneManager.GetActiveScene().name.Equals("Interactive")))
			{
				return false;
			}
			string text = Singleton<ADV>.Instance.interactiveFile + "_" + Singleton<ADV>.Instance.interactiveFileNo;
			if (!text.Equals("vk_interactive_00_000_00"))
			{
				return false;
			}
			return true;
		}

		private void LateUpdate()
		{
			if (!CheckDo())
			{
				return;
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			moveFan_.Rotate(0f, 0f, moveValue_);
			if (!GlobalVRKanojo.m_grabbedObjName_.Equals("im_electricFan"))
			{
				if (0f < moveAddValue_)
				{
					moveAddValue_--;
					if (moveAddValue_ < 0f)
					{
						moveAddValue_ = 0f;
					}
					moveValue_ += moveAddValue_;
				}
				if (skirtGo_)
				{
					skirtGo_ = false;
					female.SetClothExternal(new Vector3(0f, 0f, 0f));
				}
				return;
			}
			if (moveAddValue_ < 20f)
			{
				moveAddValue_++;
			}
			moveValue_ += moveAddValue_;
			moveFan_.Rotate(0f, 0f, moveValue_);
			if (null == fanSkirtTaregetFrom_ || null == fanSkirtTaregetTo_)
			{
				return;
			}
			float num = Vector3.Distance(fanSkirtTaregetFrom_.position, fanSkirtTaregetTo_.position);
			if (0.45f < num)
			{
				if (skirtGo_)
				{
					skirtGo_ = false;
					female.SetClothExternal(new Vector3(0f, 0f, 0f));
				}
				return;
			}
			Vector3 vector = base.transform.TransformDirection(Vector3.forward);
			GameObject referenceInfo = female.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			if (!(null != referenceInfo))
			{
				return;
			}
			Vector3 position = referenceInfo.transform.position;
			Vector3 to = base.transform.position - position;
			float num2 = Vector3.Angle(vector, to);
			if (100f < num2 && num2 <= 160f)
			{
				float y = Mathf.Lerp(12f, 10f, num);
				female.SetClothExternal(new Vector3(0f, y, 0f));
				if (!skirtGo_)
				{
					skirtGo_ = true;
				}
			}
			else if (skirtGo_)
			{
				skirtGo_ = false;
				female.SetClothExternal(new Vector3(0f, 0f, 0f));
			}
		}
	}
}
