using UnityEngine;

internal class SyncHierarchySet
{
	public Transform src;

	public Transform dst;

	public SyncHierarchySet(Transform src, Transform dst)
	{
		this.src = src;
		this.dst = dst;
	}

	public void Update()
	{
		dst.localPosition = src.localPosition;
		dst.localRotation = src.localRotation;
		dst.localScale = src.localScale;
	}
}
