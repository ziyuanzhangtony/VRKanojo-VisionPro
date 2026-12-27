using UnityEngine;

namespace VRKanojo
{
	public class SakuraKokanRandom : MonoBehaviour
	{
		[Header("Rotation")]
		public Transform Kokan_s;

		public bool roteFlag;

		private float rx;

		private float ry;

		private float rz;

		private float gorlx;

		private float gorly;

		private float gorlz;

		private float time_;

		[Header("Semen")]
		public Transform Semen_;

		private bool semenFlag;

		private float semenSetTime;

		private float semenLimit;

		private void LateUpdate()
		{
			if (roteFlag)
			{
				if (time_ <= 0f)
				{
					gorlx = Random.Range(-10f, 10f);
					gorly = Random.Range(-10f, 10f);
					gorlz = Random.Range(-10f, 10f);
				}
				time_ += Time.deltaTime;
				if (1f <= time_)
				{
					time_ = 0f;
				}
				rx = Mathf.Lerp(rx, gorlx, 0.02f);
				ry = Mathf.Lerp(ry, gorly, 0.02f);
				rz = Mathf.Lerp(rz, gorlz, 0.02f);
				Kokan_s.localEulerAngles = new Vector3(rx, ry, rz);
			}
			if (semenFlag)
			{
				SemenNow();
			}
		}

		public void SetRoteZero()
		{
			Kokan_s.localEulerAngles = Vector3.zero;
		}

		public void StartSemen()
		{
			semenFlag = true;
		}

		public void EndSemen()
		{
			semenFlag = false;
		}

		private void SemenNow()
		{
			semenSetTime += Time.deltaTime;
			if (semenLimit <= semenSetTime)
			{
				GameObject gameObject = Object.Instantiate(Semen_.gameObject);
				gameObject.transform.SetParent(Semen_.parent);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
				gameObject.GetComponent<SakuraSemenController>().StartSemen();
				semenLimit = Random.Range(0f, 0.5f);
				semenSetTime = 0f;
			}
		}
	}
}
