using Manager;
using UnityEngine;

public class DummySkin : MonoBehaviour
{
	public string RootBone;

	public string Parrent;

	public Vector3 localPosition;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SettingInit()
	{
		if (!(Singleton<Character>.Instance != null))
		{
			return;
		}
		CharFemale female = Singleton<Character>.Instance.GetFemale(0);
		if (!(female != null))
		{
			return;
		}
		GameObject gameObject = GameObject.Find(RootBone);
		if (gameObject != null)
		{
			SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
			if (component != null)
			{
				component.rootBone = gameObject.transform;
			}
		}
		GameObject gameObject2 = GameObject.Find(Parrent);
		if (gameObject2 != null)
		{
			base.transform.SetParent(gameObject2.transform);
			base.transform.localPosition = localPosition;
		}
	}
}
