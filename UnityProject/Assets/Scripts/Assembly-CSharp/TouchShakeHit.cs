using UnityEngine;

public class TouchShakeHit : MonoBehaviour
{
	private TouchShakeReaction shake;

	public void Setup(TouchShakeReaction shake)
	{
		this.shake = shake;
	}

	public void Shake(TouchShakeHand hand, Vector3 pos, Vector3 v)
	{
		shake.Shake(hand, pos, v);
	}
}
