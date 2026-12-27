using System;
using System.Collections.Generic;
using IllusionUtility.SetUtility;
using UnityEngine;

public class ShapeInfoSample : ShapeInfoBase
{
	public enum DstBoneName
	{
		cf_J_Root = 0,
		cf_J_Root_s = 1,
		cf_J_Spine01_s = 2,
		cf_J_Spine02_s = 3,
		cf_J_Spine03_s = 4,
		cf_J_Spine02_ss = 5
	}

	public enum SrcBoneName
	{
		cf_J_Root_height = 0,
		cf_J_Root_1 = 1,
		cf_J_Spine01_s_sx = 2,
		cf_J_Spine01_s_sz = 3,
		cf_J_Spine02_s_sx = 4,
		cf_J_Spine02_s_sz = 5,
		cf_J_Spine03_s_tx = 6,
		cf_J_Spine03_s_ty = 7,
		cf_J_Spine03_s_rz = 8,
		cf_J_Spine02_ss_ty = 9,
		cf_J_Spine02_ss_rx = 10
	}

	private bool initEnd;

	public override void InitShapeInfo(string assetBundleAnmKey, string assetBundleCategory, string resAnmKeyInfoPath, string resCateInfoPath, Transform trfObj)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		DstBoneName[] array = (DstBoneName[])Enum.GetValues(typeof(DstBoneName));
		DstBoneName[] array2 = array;
		foreach (DstBoneName dstBoneName in array2)
		{
			dictionary[dstBoneName.ToString()] = (int)dstBoneName;
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		SrcBoneName[] array3 = (SrcBoneName[])Enum.GetValues(typeof(SrcBoneName));
		SrcBoneName[] array4 = array3;
		foreach (SrcBoneName srcBoneName in array4)
		{
			dictionary2[srcBoneName.ToString()] = (int)srcBoneName;
		}
		InitShapeInfoBase(assetBundleAnmKey, assetBundleCategory, resAnmKeyInfoPath, resCateInfoPath, trfObj, dictionary, dictionary2);
		initEnd = true;
	}

	public override void Update()
	{
		if (initEnd)
		{
			dictDstBoneInfo[0].trfBone.SetLocalScale(dictSrcBoneInfo[0].vctScl.x, dictSrcBoneInfo[0].vctScl.y, dictSrcBoneInfo[0].vctScl.z);
			dictDstBoneInfo[1].trfBone.SetLocalScale(dictSrcBoneInfo[1].vctScl.x, dictSrcBoneInfo[1].vctScl.y, dictSrcBoneInfo[1].vctScl.z);
			dictDstBoneInfo[2].trfBone.SetLocalScale(dictSrcBoneInfo[1].vctScl.x * dictSrcBoneInfo[2].vctScl.x, dictSrcBoneInfo[1].vctScl.y, dictSrcBoneInfo[1].vctScl.z * dictSrcBoneInfo[3].vctScl.z);
			dictDstBoneInfo[3].trfBone.SetLocalScale(dictSrcBoneInfo[1].vctScl.x * dictSrcBoneInfo[4].vctScl.x, dictSrcBoneInfo[1].vctScl.y, dictSrcBoneInfo[1].vctScl.z * dictSrcBoneInfo[5].vctScl.z);
			dictDstBoneInfo[4].trfBone.SetLocalPositionX(dictSrcBoneInfo[6].vctPos.x);
			dictDstBoneInfo[4].trfBone.SetLocalPositionY(dictSrcBoneInfo[7].vctPos.y);
			dictDstBoneInfo[4].trfBone.SetLocalRotation(0f, 0f, dictSrcBoneInfo[8].vctRot.z);
			dictDstBoneInfo[4].trfBone.SetLocalScale(dictSrcBoneInfo[1].vctScl.x, dictSrcBoneInfo[1].vctScl.y, dictSrcBoneInfo[1].vctScl.z);
			dictDstBoneInfo[5].trfBone.SetLocalPositionY(dictSrcBoneInfo[9].vctPos.y);
			dictDstBoneInfo[5].trfBone.SetLocalRotation(dictSrcBoneInfo[10].vctRot.x, 0f, 0f);
			dictDstBoneInfo[5].trfBone.SetLocalScale(1f, dictSrcBoneInfo[10].vctScl.y, 1f);
		}
	}
}
