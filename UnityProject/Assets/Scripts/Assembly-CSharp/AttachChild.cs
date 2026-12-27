using UnityEngine;

public class AttachChild : MonoBehaviour
{
	public Transform parent;

	public Transform child;

	public bool setlocal;

	public Vector3 localPos = new Vector3(0f, 0f, 0f);

	public Vector3 localRot = new Vector3(0f, 0f, 0f);

	public Vector3 localScl = new Vector3(1f, 1f, 1f);

	private void Awake()
	{
		if (!(child == null))
		{
			Vector3 localPosition = child.localPosition;
			Quaternion localRotation = child.localRotation;
			Vector3 localScale = child.localScale;
			child.parent = parent;
			if (setlocal)
			{
				child.transform.localRotation = Quaternion.Euler(localRot);
				child.transform.localPosition = localPos;
				child.transform.localScale = localScl;
			}
			else
			{
				child.transform.localPosition = localPosition;
				child.transform.localRotation = localRotation;
				child.transform.localScale = localScale;
			}
		}
	}
}
