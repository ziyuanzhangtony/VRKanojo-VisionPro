using UnityEngine;
using UnityEngine.SceneManagement;

public class InitScene : MonoBehaviour
{
	private void Start()
	{
		SceneManager.LoadScene("Init2", LoadSceneMode.Single);
		Object.Destroy(base.gameObject);
	}
}
