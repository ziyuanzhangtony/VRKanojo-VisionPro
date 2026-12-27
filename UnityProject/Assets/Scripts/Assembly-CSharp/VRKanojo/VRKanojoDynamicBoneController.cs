using System.Collections.Generic;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class VRKanojoDynamicBoneController : MonoBehaviour
	{
		[SerializeField]
		private Transform[] dynamicBoneTargets_;

		[SerializeField]
		private Transform[] dynamicBoneTargetsV2_;

		private Dictionary<string, DynamicBone_VRKanojo[]> dynamicBoneDic_ = new Dictionary<string, DynamicBone_VRKanojo[]>();

		private Dictionary<string, DynamicBone_Ver02[]> dynamicBoneDicV2_ = new Dictionary<string, DynamicBone_Ver02[]>();

		private void Start()
		{
			if (dynamicBoneTargets_ != null)
			{
				for (int i = 0; i < dynamicBoneTargets_.Length; i++)
				{
					dynamicBoneDic_[dynamicBoneTargets_[i].name] = dynamicBoneTargets_[i].GetComponents<DynamicBone_VRKanojo>();
				}
			}
			if (dynamicBoneTargetsV2_ != null)
			{
				for (int j = 0; j < dynamicBoneTargetsV2_.Length; j++)
				{
					dynamicBoneDicV2_[dynamicBoneTargetsV2_[j].name] = dynamicBoneTargetsV2_[j].GetComponents<DynamicBone_Ver02>();
				}
			}
			SetHitCollider();
		}

		public void SetHitCollider()
		{
			if (!Singleton<Scene>.IsInstance())
			{
				return;
			}
			foreach (KeyValuePair<string, DynamicBone_VRKanojo[]> item in dynamicBoneDic_)
			{
				for (int i = 0; i < item.Value.Length; i++)
				{
					for (int j = 0; j < Singleton<Scene>.Instance.VRKanojoCommandControl_.d_DynamicBoneColliders_.Length; j++)
					{
						item.Value[i].m_Colliders.Add(Singleton<Scene>.Instance.VRKanojoCommandControl_.d_DynamicBoneColliders_[j]);
					}
				}
			}
			if (base.gameObject.name.Equals("p_cf_head_bone"))
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				foreach (KeyValuePair<string, DynamicBone_VRKanojo[]> item2 in dynamicBoneDic_)
				{
					if (item2.Key.Equals("p_cf_head_bone"))
					{
						continue;
					}
					for (int k = 0; k < item2.Value.Length; k++)
					{
						if (female.femaleBody.dictTransBone.ContainsKey("cf_J_Spine03_s"))
						{
							item2.Value[k].m_Colliders.Add(female.femaleBody.dictTransBone["cf_J_Spine03_s"].GetComponent<DynamicBoneCollider>());
						}
					}
				}
			}
			foreach (KeyValuePair<string, DynamicBone_Ver02[]> item3 in dynamicBoneDicV2_)
			{
				for (int l = 0; l < item3.Value.Length; l++)
				{
					for (int m = 0; m < Singleton<Scene>.Instance.VRKanojoCommandControl_.d_DynamicBoneColliders_.Length; m++)
					{
						item3.Value[l].Colliders.Add(Singleton<Scene>.Instance.VRKanojoCommandControl_.d_DynamicBoneColliders_[m]);
					}
				}
			}
		}
	}
}
