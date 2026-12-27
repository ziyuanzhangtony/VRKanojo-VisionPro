using UnityEngine;

public class AttachAnimeObj : MonoBehaviour
{
	public Animator animator;

	public Transform useTrans;

	public GameObject item;

	protected Transform attachTrans;

	protected Vector3 attachOffsetPos;

	protected Vector3 attachOffsetRot;

	protected void Start()
	{
	}

	protected void Update()
	{
	}

	protected void LateUpdate()
	{
		if (!(useTrans == null) && !(attachTrans == null))
		{
			useTrans.rotation = attachTrans.rotation * Quaternion.Euler(attachOffsetRot);
			useTrans.position = attachTrans.position + base.transform.rotation * attachOffsetPos;
		}
	}

	public void Attach(Transform trans, Vector3 offsetPos, Vector3 offsetRot)
	{
		attachTrans = trans;
		attachOffsetPos = offsetPos;
		attachOffsetRot = offsetRot;
	}

	public void Detach()
	{
		attachTrans = null;
		attachOffsetPos = Vector3.zero;
		attachOffsetRot = Vector3.zero;
	}

	public void SetFloat(string name, float val)
	{
		animator.SetFloat(name, val);
	}

	public void SetFloat(int id, float val)
	{
		animator.SetFloat(id, val);
	}

	public void Play(string name)
	{
		animator.Play(name);
	}

	public void ShowItem(bool show)
	{
		if (item != null)
		{
			item.SetActive(show);
		}
	}
}
