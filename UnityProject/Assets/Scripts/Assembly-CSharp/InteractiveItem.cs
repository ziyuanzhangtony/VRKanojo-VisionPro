using System;
using UnityEngine;

[Serializable]
public class InteractiveItem
{
	public string AnimName = string.Empty;

	public string curObj = string.Empty;

	public string parent = string.Empty;

	public string target = string.Empty;

	public Vector3 pos;

	public Vector3 rot;

	public Vector3 scale;

	public string defParentName;

	public bool useColl;

	public bool useGravity;

	public bool useKinematic;

	public Vector3 defPos;

	public Vector3 defRot;

	public Vector3 defScale;
}
