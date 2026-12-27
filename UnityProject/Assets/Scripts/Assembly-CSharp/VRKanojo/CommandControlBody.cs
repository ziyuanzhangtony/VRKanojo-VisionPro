using System.Collections.Generic;
using UnityEngine;

namespace VRKanojo
{
	public class CommandControlBody : MonoBehaviour
	{
		public Transform[] commandTarget;

		public AudioSource[] stepSoundLR;

		public Transform[] HandLR;

		public Transform[] Head;

		public Transform[] ShoulderLR;

		public Transform[] Siri;

		public Transform[] FootRL;

		public Dictionary<string, MeshCollider> HitColliderALL_ = new Dictionary<string, MeshCollider>();

		private void Start()
		{
			HitColliderALL_.Clear();
			FindHitColliderALL();
		}

		private void FindHitColliderALL()
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("VRHitCollisionBody");
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GetComponent<MeshRenderer>().enabled = false;
				HitColliderALL_[array[i].name] = array[i].GetComponent<MeshCollider>();
			}
		}
	}
}
