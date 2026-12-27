using UnityEngine;
using VRKanojo;

public class TimeIconControlChild : MonoBehaviour
{
	[SerializeField]
	private TimeIconControl TimeIconControl_;

	private void Start()
	{
		if (null == TimeIconControl_)
		{
			TimeIconControl_ = base.transform.parent.gameObject.GetComponent<TimeIconControl>();
		}
	}

	public void EndCount()
	{
		TimeIconControl_.TImeIconCountEnd();
	}
}
