using UnityEngine;

public class IKOBJ : MonoBehaviour
{
	[Header("---IKOBJs------------")]
	public GameObject[] _IKOBJs;

	[Header("---hands-------------")]
	public GameObject[] _hands;

	[Header("---Legs--------------")]
	public GameObject[] _leftLegOBJs;

	public GameObject[] _rigltLegOBJs;

	public float hoseiRightLeg;

	public float hoseiRightLeg2;

	public float hoseiLeftLeg;

	public float hoseiLeftLeg2;

	[Header("---Elbows-------------")]
	public Transform _LeftElbowBase;

	public Transform[] _leftElbowOBJs;

	public Transform _RightElbowBase;

	public Transform[] _rigltElbowOBJs;

	public float hoseiLeftElbow;

	public float hoseiLeftElbow2;

	public float hoseiRightElbow;

	public float hoseiRightElbow2;

	private void Update()
	{
		if (_hands != null && 0 < _hands.Length)
		{
			_hands[0].transform.localScale = Vector3.one;
			_hands[1].transform.localScale = Vector3.one;
		}
		if (_leftLegOBJs != null && 0 < _leftLegOBJs.Length)
		{
			_leftLegOBJs[2].transform.localRotation = new Quaternion(hoseiLeftLeg2 - _leftLegOBJs[0].transform.localRotation.x, _leftLegOBJs[0].transform.localRotation.y, _leftLegOBJs[0].transform.localRotation.z, _leftLegOBJs[0].transform.localRotation.w);
			_leftLegOBJs[4].transform.localRotation = new Quaternion(_leftLegOBJs[0].transform.localRotation.x - hoseiLeftLeg, _leftLegOBJs[0].transform.localRotation.y, _leftLegOBJs[0].transform.localRotation.z, _leftLegOBJs[0].transform.localRotation.w);
		}
		if (_rigltLegOBJs != null && 0 < _rigltLegOBJs.Length)
		{
			_rigltLegOBJs[2].transform.localRotation = new Quaternion(_rigltLegOBJs[0].transform.localRotation.x - hoseiRightLeg2, _rigltLegOBJs[0].transform.localRotation.y, _rigltLegOBJs[0].transform.localRotation.z, _rigltLegOBJs[0].transform.localRotation.w);
			_rigltLegOBJs[4].transform.localRotation = new Quaternion(_rigltLegOBJs[0].transform.localRotation.x - hoseiRightLeg, _rigltLegOBJs[0].transform.localRotation.y, _rigltLegOBJs[0].transform.localRotation.z, _rigltLegOBJs[0].transform.localRotation.w);
		}
		if (_leftElbowOBJs != null && 0 < _leftElbowOBJs.Length)
		{
			_leftElbowOBJs[0].localRotation = new Quaternion(_LeftElbowBase.localRotation.x - hoseiLeftElbow2, _LeftElbowBase.localRotation.y, _LeftElbowBase.localRotation.z, _LeftElbowBase.localRotation.w);
			_leftElbowOBJs[1].localRotation = new Quaternion(_LeftElbowBase.localRotation.x - hoseiLeftElbow, _LeftElbowBase.localRotation.y, _LeftElbowBase.localRotation.z, _LeftElbowBase.localRotation.w);
		}
		if (_rigltElbowOBJs != null && 0 < _rigltElbowOBJs.Length)
		{
			_rigltElbowOBJs[0].localRotation = new Quaternion(_RightElbowBase.localRotation.x - hoseiRightElbow2, _RightElbowBase.localRotation.y, _RightElbowBase.localRotation.z, _RightElbowBase.localRotation.w);
			_rigltElbowOBJs[1].localRotation = new Quaternion(_RightElbowBase.localRotation.x - hoseiRightElbow, _RightElbowBase.localRotation.y, _RightElbowBase.localRotation.z, _RightElbowBase.localRotation.w);
		}
	}
}
