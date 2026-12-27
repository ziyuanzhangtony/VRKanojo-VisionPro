using UnityEngine;

public class ManWeight : MonoBehaviour
{
	[SerializeField]
	[Header("MAN")]
	[Header("------------------------------")]
	private GameObject _manOBJ;

	[SerializeField]
	[Header("Man Skins")]
	private GameObject _manSkinsRoot;

	[Header("------------------------------")]
	[SerializeField]
	[Header("Clothes")]
	private GameObject _ClothesRoot;

	private void Start()
	{
		if ((bool)_manSkinsRoot)
		{
			WeightCopy(_manSkinsRoot);
		}
		if ((bool)_ClothesRoot)
		{
			WeightCopy(_ClothesRoot);
		}
	}

	private void WeightCopy(GameObject _obj)
	{
		AssignedAnotherWeights assignedAnotherWeights = new AssignedAnotherWeights();
		if (assignedAnotherWeights != null)
		{
			if ((bool)_manOBJ)
			{
				assignedAnotherWeights.CreateBoneList(_manOBJ, "cm_J");
			}
			assignedAnotherWeights.AssignedWeights(_obj, "cm_J_Root");
			assignedAnotherWeights = null;
		}
	}
}
