using Manager;
using ParticlePlayground;
using UnityEngine;

public class SOAPBubbles : MonoBehaviour
{
	public PlaygroundParticlesC Head;

	public PlaygroundParticlesC Body;

	public PlaygroundParticlesC Breast;

	public ScaleMethod scaleMethodHead;

	public int downResolutionHead = 1;

	public int downResolutionBody = 1;

	public int downResolutionBreast = 1;

	public string AssetPath_;

	public string fileName;

	public string bodyTop;

	public string bodyRootName;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		ResetReference();
	}

	private void Init()
	{
		GameObject gameObject = GameObject.Find("P_usirogami_A");
		if (gameObject != null && Head != null)
		{
			Head.worldObject = PlaygroundParticlesC.NewWorldObject(gameObject.transform);
		}
		GameObject gameObject2 = GameObject.Find("cf_O_body_01");
		if (gameObject2 != null && Body != null)
		{
			Body.skinnedWorldObject = PlaygroundParticlesC.NewSkinnedWorldObject(gameObject2.transform);
			Body.skinnedWorldObject.downResolution = downResolutionBody;
		}
		GameObject gameObject3 = GameObject.Find("cf_O_body_00");
		if (gameObject3 != null && Breast != null)
		{
			Breast.skinnedWorldObject = PlaygroundParticlesC.NewSkinnedWorldObject(gameObject3.transform);
			Breast.skinnedWorldObject.downResolution = downResolutionBreast;
		}
	}

	public void Init(string headName, string bodyName, string breastName)
	{
		CharFemale female = Singleton<Character>.Instance.GetFemale(0);
		if (!(female != null))
		{
			return;
		}
		if (Head != null)
		{
			if (Head.source == SOURCEC.WorldObject)
			{
				GameObject gameObject = GameObject.Find(headName);
				if (gameObject != null)
				{
					Head.worldObject = PlaygroundParticlesC.NewWorldObject(gameObject.transform);
					Head.worldObject.scaleMethod = scaleMethodHead;
				}
			}
			else if (Head.source == SOURCEC.SkinnedWorldObject)
			{
				GameObject gameObject2 = GameObject.Find(fileName);
				if (gameObject2 == null)
				{
					gameObject2 = CommonLib.LoadAsset<GameObject>(AssetPath_, fileName, true, string.Empty);
				}
				if (gameObject2 != null)
				{
					Head.skinnedWorldObject = PlaygroundParticlesC.NewSkinnedWorldObject(gameObject2.transform);
					Head.skinnedWorldObject.downResolution = downResolutionHead;
					DummySkin component = gameObject2.GetComponent<DummySkin>();
					if (component != null)
					{
						component.SettingInit();
					}
				}
			}
		}
		GameObject gameObject3 = GameObject.Find(bodyTop);
		if (!(gameObject3 != null))
		{
			return;
		}
		Transform transform = gameObject3.transform.FindChild(bodyRootName);
		if (transform != null)
		{
			GameObject gameObject4 = null;
			GameObject gameObject5 = null;
			if (transform.gameObject.activeInHierarchy)
			{
				gameObject4 = GameObject.Find(bodyName);
				gameObject5 = GameObject.Find(breastName);
			}
			else
			{
				gameObject4 = FindChild(transform.transform, bodyName);
				gameObject5 = FindChild(transform.transform, breastName);
			}
			if (Body != null && gameObject4 != null)
			{
				Body.skinnedWorldObject = PlaygroundParticlesC.NewSkinnedWorldObject(gameObject4.transform);
				Body.skinnedWorldObject.downResolution = downResolutionBody;
			}
			if (Breast != null && gameObject5 != null)
			{
				Breast.skinnedWorldObject = PlaygroundParticlesC.NewSkinnedWorldObject(gameObject5.transform);
				Breast.skinnedWorldObject.downResolution = downResolutionBreast;
			}
		}
	}

	public GameObject FindChild(Transform root, string fileName)
	{
		if (root != null)
		{
			GameObject gameObject = null;
			for (int i = 0; i < root.childCount; i++)
			{
				Transform child = root.GetChild(i);
				gameObject = ((!child.name.Contains(fileName)) ? FindChild(child, fileName) : child.gameObject);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
		}
		return null;
	}

	public void SetParticleEneble(int part)
	{
		switch (part)
		{
		case 1:
			Head.gameObject.SetActive(true);
			Body.gameObject.SetActive(false);
			Breast.gameObject.SetActive(false);
			break;
		case 2:
			Head.gameObject.SetActive(false);
			Body.gameObject.SetActive(true);
			Breast.gameObject.SetActive(true);
			break;
		case 3:
			Head.gameObject.SetActive(true);
			Body.gameObject.SetActive(true);
			Breast.gameObject.SetActive(true);
			break;
		default:
			Head.gameObject.SetActive(false);
			Body.gameObject.SetActive(false);
			Breast.gameObject.SetActive(false);
			break;
		}
	}

	public static void ResetReference()
	{
		PlaygroundC.reference = null;
	}
}
