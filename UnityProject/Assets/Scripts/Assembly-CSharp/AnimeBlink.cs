using ASA;
using UnityEngine;

public class AnimeBlink : MonoBehaviour
{
	public Animator animator;

	public int layerNo;

	public AnimationCurve curve;

	public float speed = 1f;

	private float timer;

	public Transform eyebrowOffsetBone;

	public Transform[] highlightBones;

	public float highlightUp;

	public float highlightDown;

	public void Setup(Animator animator, string eyebrow, string[] highlights)
	{
		this.animator = animator;
		eyebrowOffsetBone = ASA_Utility.FindTransform(animator.transform, eyebrow);
		if (highlights != null)
		{
			highlightBones = new Transform[highlights.Length];
			for (int i = 0; i < highlights.Length; i++)
			{
				highlightBones[i] = ASA_Utility.FindTransform(animator.transform, highlights[i]);
			}
		}
	}

	private void Update()
	{
		timer += Time.deltaTime * speed;
		float num = curve.Evaluate(timer);
		float num2 = 0f;
		if (eyebrowOffsetBone != null && eyebrowOffsetBone.localPosition.y < 0f)
		{
			float num3 = 0f - eyebrowOffsetBone.localPosition.y;
			num2 = num3 / 0.0129f * 2f;
			num += num2;
		}
		if (highlightBones != null)
		{
			float y = Mathf.Lerp(highlightUp, highlightDown, num2);
			Transform[] array = highlightBones;
			foreach (Transform transform in array)
			{
				transform.localPosition = new Vector3(transform.localPosition.x, y, transform.localPosition.z);
			}
		}
		animator.SetLayerWeight(layerNo, num);
	}
}
