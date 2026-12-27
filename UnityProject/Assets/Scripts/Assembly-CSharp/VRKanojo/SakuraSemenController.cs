using UnityEngine;

namespace VRKanojo
{
	public class SakuraSemenController : MonoBehaviour
	{
		[Header("Semen")]
		public Transform Semen_;

		public Transform[] Semens_;

		private bool semenFlag;

		private float semenTime;

		private byte semenStatus;

		private float topY;

		private float jumpSpeed;

		private void LateUpdate()
		{
			if (semenFlag)
			{
				SemenNow();
			}
		}

		public void StartSemen()
		{
			semenFlag = true;
			Semen_.localScale = Vector3.zero;
			Semen_.localPosition = Vector3.zero;
			semenTime = 0f;
			semenStatus = 0;
		}

		public void EndSemen()
		{
			semenFlag = false;
			Semen_.localScale = Vector3.zero;
		}

		private void SemenNow()
		{
			float num = 0f;
			float num2 = 0f;
			switch (semenStatus)
			{
			case 0:
			{
				topY = Random.Range(0.1f, 0.3f);
				jumpSpeed = Random.Range(5f, 15f);
				for (int j = 0; j < Semens_.Length; j++)
				{
					Semens_[j].localEulerAngles = Vector3.zero;
				}
				semenStatus = 1;
				break;
			}
			case 1:
				num = Mathf.Lerp(0f, 1f, semenTime);
				Semen_.localScale = new Vector3(1f, num, 1f);
				semenTime += Time.deltaTime * jumpSpeed * 0.5f;
				if (1f < semenTime)
				{
					for (int i = 0; i < Semens_.Length; i++)
					{
						Semens_[i].localEulerAngles = new Vector3(Random.Range(-3, 5), Random.Range(-1, 1), Random.Range(-3, 5));
					}
					semenTime = 0f;
					semenStatus = 2;
				}
				break;
			case 2:
				num2 = Mathf.Lerp(0f, topY, semenTime);
				Semen_.localPosition = new Vector3(0f, num2, 0f);
				semenTime += Time.deltaTime * jumpSpeed;
				if (1f < semenTime)
				{
					semenTime = 0f;
					semenStatus = 3;
				}
				break;
			case 3:
				num2 = Mathf.Lerp(topY, topY + 0.2f, semenTime);
				Semen_.localPosition = new Vector3(0f, num2, 0f);
				num = Mathf.Lerp(1f, 0f, semenTime);
				Semen_.localScale = new Vector3(1f, num, 1f);
				semenTime += Time.deltaTime * jumpSpeed;
				if (1f < semenTime)
				{
					semenTime = 0f;
					semenStatus = 4;
					Object.Destroy(base.gameObject);
				}
				break;
			}
		}
	}
}
