using System;
using System.Collections.Generic;
using UnityEngine;

public class HMapInfo : MonoBehaviour
{
	[Serializable]
	public class ColorCorrectionCurvesInfo
	{
		public AnimationCurve red = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		public AnimationCurve green = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		public AnimationCurve blue = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
	}

	[Serializable]
	public class SSAOProInfo
	{
		[Range(1f, 4f)]
		public int Downsampling = 1;

		[Range(0f, 16f)]
		public float Intensity = 2f;

		[Range(0.01f, 1.25f)]
		public float Radius = 0.125f;

		[Range(0f, 10f)]
		public float Distance = 1f;

		[Range(0f, 1f)]
		public float Bias = 0.1f;

		[Range(0f, 1f)]
		public float LightingContribution = 0.5f;

		[ColorUsage(false)]
		public Color OcclusionColor = Color.black;
	}

	[Serializable]
	public class BloomAndFlaresInfo
	{
		public float Intensity = 1f;

		[Range(-0.05f, 4f)]
		public float threshold = 0.5f;

		[Range(1f, 4f)]
		public int BlurIterations = 2;

		[Range(0.1f, 10f)]
		public float BlurSpread = 1.5f;
	}

	[Serializable]
	public class DepthOfFieldInfo
	{
		[Range(0f, 2f)]
		public float focalSize = 0.05f;

		[Range(0f, 1f)]
		public float aperture = 0.5f;
	}

	[Serializable]
	public class SunShaftsInfo
	{
		public string ShaftsCaster;

		public Color ThresholdColor = new Color(0.87f, 0.74f, 0.65f);

		public Color ShaftsColor = Color.white;
	}

	[Serializable]
	public class MainCamera
	{
		public ColorCorrectionCurvesInfo infoColorCorrectionCurves = new ColorCorrectionCurvesInfo();

		public SSAOProInfo infoSSAOPro = new SSAOProInfo();

		public BloomAndFlaresInfo infoBloomAndFlares = new BloomAndFlaresInfo();

		public DepthOfFieldInfo infoDepthOfField = new DepthOfFieldInfo();

		public SunShaftsInfo infoSunShafts = new SunShaftsInfo();
	}

	[Serializable]
	public class CharaLigthCommon
	{
		[Label("回転")]
		public Vector3 rot = Vector3.zero;

		[Label("色")]
		public Color color = Color.white;
	}

	[Serializable]
	public class CharaLigthFront
	{
		public CharaLigthCommon common = new CharaLigthCommon();

		[RangeLabel("強さの初期値", 0f, 1f)]
		public float initIntensity;

		[RangeLabel("強さの最小", 0f, 2f)]
		public float minIntensity;

		[RangeLabel("強さの最大", 0f, 2f)]
		public float maxIntensity;
	}

	[Serializable]
	public class CharaLigthBack
	{
		public CharaLigthCommon common = new CharaLigthCommon();
	}

	[Serializable]
	public class CharaLight
	{
		public CharaLigthFront front = new CharaLigthFront();

		public CharaLigthBack back = new CharaLigthBack();
	}

	[Serializable]
	public class MapInfo
	{
		public string name;

		public int mapId;

		public MainCamera camera;

		public CharaLight chara;
	}

	public List<MapInfo> lstMapInfo = new List<MapInfo>();
}
