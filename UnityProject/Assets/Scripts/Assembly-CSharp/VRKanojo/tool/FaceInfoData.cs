using System;
using UnityEngine;

namespace VRKanojo.tool
{
	public class FaceInfoData : ScriptableObject
	{
		[Serializable]
		public struct SkinMeshData
		{
			public int no;

			public float value;
		}

		public int maxMesh;

		public SkinMeshData[] SkinMeshData_;

		public SkinMeshData[] HaMeshData_;

		public SkinMeshData[] BeroMeshData_;

		public SkinMeshData[] MatsugeMeshData_;

		public SkinMeshData[] MayugeMeshData_;

		public float HohoAka_;

		public float Namida_tare_;

		public float Namida_;

		public int leftHilighValue;

		public int rightHilighValue;

		public float mabataki_L_Y;

		public float mabataki_R_Y;

		public float agoX;

		public float mayuge_core_Y;

		public float mayuge_L_core_Y;

		public float mayuge_R_core_Y;

		public bool hilightFlag;

		public bool hilightPuruPuruFlag;

		public float eyeOpenMin;

		public float eyeOpenMax;
	}
}
