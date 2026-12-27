using System.Collections.Generic;
using UnityEngine;

public class FindAssist
{
	public Dictionary<string, GameObject> dictObjName { get; private set; }

	public Dictionary<string, List<GameObject>> dictTagName { get; private set; }

	public void Initialize(Transform trf)
	{
		dictObjName = new Dictionary<string, GameObject>();
		dictTagName = new Dictionary<string, List<GameObject>>();
		FindAll(trf);
	}

	private void FindAll(Transform trf)
	{
		if (!dictObjName.ContainsKey(trf.gameObject.name))
		{
			dictObjName[trf.gameObject.name] = trf.gameObject;
		}
		string tag = trf.gameObject.tag;
		if (string.Empty != tag)
		{
			List<GameObject> value = null;
			if (!dictTagName.TryGetValue(tag, out value))
			{
				value = new List<GameObject>();
				dictTagName[tag] = value;
			}
			value.Add(trf.gameObject);
		}
		for (int i = 0; i < trf.childCount; i++)
		{
			FindAll(trf.GetChild(i));
		}
	}

	public GameObject GetObjectFromName(string objName)
	{
		if (dictObjName == null)
		{
			return null;
		}
		GameObject value = null;
		dictObjName.TryGetValue(objName, out value);
		return value;
	}

	public List<GameObject> GetObjectFromTag(string tagName)
	{
		if (dictTagName == null)
		{
			return null;
		}
		List<GameObject> value = null;
		dictTagName.TryGetValue(tagName, out value);
		return value;
	}
}
