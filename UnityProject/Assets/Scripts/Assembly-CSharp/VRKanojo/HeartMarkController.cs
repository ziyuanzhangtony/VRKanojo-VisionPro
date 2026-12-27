using Manager;
using UnityEngine;

namespace VRKanojo
{
	[RequireComponent(typeof(Animator))]
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class HeartMarkController : MonoBehaviour
	{
		[SerializeField]
		protected SkinnedMeshRenderer xtc_gage_mat;

		[SerializeField]
		protected Animator xtc_gage_anim;

		private void Update()
		{
			base.transform.localScale = ((Manager.Config.IntputData.hInteracticeType != 0) ? Vector3.one : Vector3.zero);
		}

		public void SetActiveMode(bool flag_)
		{
			base.gameObject.SetActive(flag_);
		}

		public void ChangeValue(float value_)
		{
			if (null != xtc_gage_anim)
			{
				xtc_gage_anim.speed = value_ * 10f;
			}
			if (null != xtc_gage_mat)
			{
				Color color = xtc_gage_mat.material.GetColor("_Color");
				color.a = value_;
				xtc_gage_mat.material.SetColor("_Color", color);
			}
		}
	}
}
