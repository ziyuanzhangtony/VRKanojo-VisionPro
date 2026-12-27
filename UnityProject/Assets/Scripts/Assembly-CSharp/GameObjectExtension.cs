using UnityEngine;

public static class GameObjectExtension
{
	public static void SetLayer(this GameObject gameObject, int layerNo, bool needSetChildrens = true)
	{
		if (gameObject == null)
		{
			return;
		}
		gameObject.layer = layerNo;
		if (!needSetChildrens)
		{
			return;
		}
		foreach (Transform item in gameObject.transform)
		{
			item.gameObject.SetLayer(layerNo, needSetChildrens);
		}
	}

	public static void SetMaterial(this GameObject gameObject, Material setMaterial, bool needSetChildrens = true)
	{
		if (gameObject == null)
		{
			return;
		}
		if ((bool)gameObject.GetComponent<Renderer>())
		{
			gameObject.GetComponent<Renderer>().material = setMaterial;
		}
		if (!needSetChildrens)
		{
			return;
		}
		foreach (Transform item in gameObject.transform)
		{
			item.gameObject.SetMaterial(setMaterial, needSetChildrens);
		}
	}
}
