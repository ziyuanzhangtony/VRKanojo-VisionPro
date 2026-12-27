using UnityEngine;

public class CandleController : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem flame_;

	private bool flameFlag;

	public void LighterPlayStop(bool flag_)
	{
		if (null != flame_)
		{
			if (flag_)
			{
				flame_.Play();
			}
			else
			{
				flame_.Stop();
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!flameFlag && collision.gameObject.name.Equals("Lighter"))
		{
			flameFlag = true;
			LighterPlayStop(true);
		}
	}
}
