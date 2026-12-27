using System;
using System.Collections.Generic;
using UnityEngine;

public class EliminateScale : MonoBehaviour
{
	public enum EliminateScaleKind
	{
		ALL = 0,
		X = 1,
		Y = 2,
		Z = 3,
		XY = 4,
		XZ = 5,
		YZ = 6,
		NONE = 7
	}

	[Serializable]
	public class ShapeMove
	{
		public int numShape;

		public Vector3 posMax;

		public Vector3 posMin;

		public Vector3 rotMax;

		public Vector3 rotMin;
	}

	[Tooltip("省きたいスケール軸")]
	public EliminateScaleKind kind;

	public List<ShapeMove> lstShape = new List<ShapeMove>();

	[Header("Debug表示")]
	public Vector3 defScale = Vector3.one;

	public Vector3 defPositon = Vector3.zero;

	public Quaternion defRotation = Quaternion.identity;

	public CharCustom custom;

	private void Start()
	{
		defScale = base.transform.lossyScale;
		defPositon = base.transform.localPosition;
		defRotation = base.transform.localRotation;
	}

	private void LateUpdate()
	{
		Vector3 lossyScale = base.transform.lossyScale;
		Vector3 localScale = base.transform.localScale;
		base.transform.localScale = new Vector3((kind != EliminateScaleKind.ALL && kind != EliminateScaleKind.X && kind != EliminateScaleKind.XY && kind != EliminateScaleKind.XZ) ? localScale.x : (localScale.x / lossyScale.x * defScale.x), (kind != EliminateScaleKind.ALL && kind != EliminateScaleKind.Y && kind != EliminateScaleKind.XY && kind != EliminateScaleKind.YZ) ? localScale.y : (localScale.y / lossyScale.y * defScale.y), (kind != EliminateScaleKind.ALL && kind != EliminateScaleKind.Z && kind != EliminateScaleKind.XZ && kind != EliminateScaleKind.YZ) ? localScale.z : (localScale.z / lossyScale.z * defScale.z));
		if (custom != null)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			for (int i = 0; i < lstShape.Count; i++)
			{
				float shapeBodyValue = custom.GetShapeBodyValue(Mathf.Max(lstShape[i].numShape, 0));
				zero += ((!(shapeBodyValue >= 0.5f)) ? Vector3.Lerp(lstShape[i].posMin, Vector3.zero, Mathf.InverseLerp(0f, 0.5f, shapeBodyValue)) : Vector3.Lerp(Vector3.zero, lstShape[i].posMax, Mathf.InverseLerp(0.5f, 1f, shapeBodyValue)));
				zero2 += ((!(shapeBodyValue >= 0.5f)) ? Vector3.Lerp(lstShape[i].rotMin, Vector3.zero, Mathf.InverseLerp(0f, 0.5f, shapeBodyValue)) : Vector3.Lerp(Vector3.zero, lstShape[i].rotMax, Mathf.InverseLerp(0.5f, 1f, shapeBodyValue)));
			}
			base.transform.localPosition = defPositon + zero;
			base.transform.localRotation = defRotation * Quaternion.Euler(zero2);
		}
	}
}
