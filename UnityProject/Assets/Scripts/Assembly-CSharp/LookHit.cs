using UnityEngine;

public class LookHit : MonoBehaviour
{
	private bool isNowDragging;

	public bool IsNowDragging
	{
		get
		{
			return isNowDragging;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnMouseDown()
	{
		Debug.Log("ClickDown");
		isNowDragging = true;
	}

	private void OnMouseUp()
	{
		Debug.Log("ClickUp");
		isNowDragging = false;
	}

	private void OnCollisionEnter(Collision col)
	{
		Debug.Log("col_enter:" + col.gameObject.name);
	}

	private void OnCollisionExit(Collision col)
	{
		Debug.Log("col_end:" + col.gameObject.name);
	}

	private void OnCollisionStay(Collision col)
	{
		Debug.Log("col_stay:" + col.gameObject.name);
	}

	private void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.tag == "CollDels")
		{
			col.gameObject.GetComponent<Renderer>().enabled = false;
		}
	}

	private void OnTriggerExit(Collider col)
	{
		if (col.gameObject.tag == "CollDels")
		{
			col.gameObject.GetComponent<Renderer>().enabled = true;
		}
	}

	private void OnTriggerStay(Collider col)
	{
		if (col.gameObject.name == "Floor")
		{
			Debug.Log("Hit Floor tag object");
		}
	}
}
