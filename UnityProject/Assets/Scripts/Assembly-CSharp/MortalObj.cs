using System.Collections.Generic;
using UnityEngine;

public class MortalObj : MonoBehaviour
{
	public float spanOfLife = 1f;

	private float timer;

	private List<Transform> childs = new List<Transform>();

	private void Awake()
	{
		SetupChilds(base.transform);
	}

	private void SetupChilds(Transform trans)
	{
		for (int i = 0; i < trans.childCount; i++)
		{
			Transform child = trans.GetChild(i);
			childs.Add(child);
			SetupChilds(child);
		}
	}

	private void Update()
	{
		timer += Time.deltaTime;
		if (timer > spanOfLife)
		{
			Kill();
		}
	}

	public void Kill()
	{
		foreach (Transform child in childs)
		{
			child.SetParent(base.transform);
		}
		Object.Destroy(base.gameObject);
	}
}
