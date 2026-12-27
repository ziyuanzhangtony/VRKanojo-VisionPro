using UnityEngine;

public class SpawnPrefabOnClickC : MonoBehaviour
{
	public GameObject prefab;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hitInfo;
			if (Physics.Raycast(ray, out hitInfo, 100f))
			{
				Object.Instantiate(prefab, hitInfo.point, Quaternion.identity);
			}
		}
	}
}
