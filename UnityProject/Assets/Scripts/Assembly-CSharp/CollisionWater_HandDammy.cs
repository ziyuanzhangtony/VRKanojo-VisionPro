using System.Collections;
using Manager;
using UnityEngine;

public class CollisionWater_HandDammy : MonoBehaviour
{
	public GameObject oHandTargetObj;

	public string sHandTargetObjName;

	public Vector3 lastHandPosition = default(Vector3);

	public int iColMaskID = 1;

	public GameObject oSplashWater;

	public GameObject oSplashVecWater;

	public CollisionWater_HandStatus TouchStatus;

	private Vector3 vVelocity;

	public Vector3 localVelocityOldPosition = default(Vector3);

	private float elapsedTime;

	private float waitTime;

	private void Start()
	{
	}

	private void Update()
	{
		if (oHandTargetObj == null)
		{
			vInit();
		}
		if (oHandTargetObj != null)
		{
			base.transform.position = oHandTargetObj.transform.position;
			base.transform.rotation = oHandTargetObj.transform.rotation;
			elapsedTime = Time.deltaTime;
			vVelocity.x = (base.transform.position.x - localVelocityOldPosition.x) / elapsedTime;
			vVelocity.y = (base.transform.position.y - localVelocityOldPosition.y) / elapsedTime;
			vVelocity.z = (base.transform.position.z - localVelocityOldPosition.z) / elapsedTime;
			localVelocityOldPosition = base.transform.position;
		}
	}

	private void vInit()
	{
		if (oHandTargetObj == null)
		{
			oHandTargetObj = GameObject.Find(sHandTargetObjName);
		}
	}

	private void OnTriggerEnter(Collider col)
	{
		if (!(oHandTargetObj == null) && !(col.tag != "Water") && oHandTargetObj.activeInHierarchy && TouchStatus != CollisionWater_HandStatus.Touch && col.name == "Collider_WaterSurface")
		{
			Singleton<WaterCollision>.Instance.HitWaterEnter(this, col);
			if (0 < Manager.Config.ImageEffectData.Quality_)
			{
				StartCoroutine("ActiveParticle_WaterSplashBase");
			}
			TouchStatus = CollisionWater_HandStatus.Touch;
		}
	}

	private void OnTriggerStay(Collider col)
	{
		waitTime += Time.deltaTime;
		if (!(waitTime < 0.05f))
		{
			waitTime = 0f;
			if (!(oHandTargetObj == null) && !(col.tag != "Water") && oHandTargetObj.activeInHierarchy && col.name == "Collider_WaterSurface")
			{
				Singleton<WaterCollision>.Instance.HitWaterStay(this, col);
			}
		}
	}

	private void OnTriggerExit(Collider col)
	{
		if (!(oHandTargetObj == null) && !(col.tag != "Water") && col.name == "Collider_WaterSurface")
		{
			TouchStatus = CollisionWater_HandStatus.noTouch;
			if (0 < Manager.Config.ImageEffectData.Quality_)
			{
				StartCoroutine("ActiveParticle_WaterSplashVector");
			}
		}
	}

	private IEnumerator ActiveParticle_WaterSplashBase()
	{
		float watarSurfaceY = 0.5f;
		float fSpeedY = 0f;
		float fYpos = 0.02f;
		if (!(base.transform.position.y < watarSurfaceY) && !(-0.02f < vVelocity.y))
		{
			fSpeedY = vVelocity.y * -1f;
			if (!(fSpeedY < 0.2f))
			{
				fSpeedY = Mathf.Clamp(fSpeedY, 0.1f, 0.8f);
				GameObject obj = (GameObject)Object.Instantiate(oSplashWater, new Vector3(base.transform.position.x, watarSurfaceY + fYpos, base.transform.position.z), Quaternion.identity);
				ParticleSystem oParticle = null;
				oParticle = obj.GetComponentInChildren<ParticleSystem>();
				oParticle.startSpeed = fSpeedY;
				oParticle.Play();
				Object.Destroy(obj, 2f);
			}
		}
		yield break;
	}

	private IEnumerator ActiveParticle_WaterSplashVector()
	{
		float watarSurfaceY = 0.5f;
		float fSpeedY = 0f;
		if (!(-0.05f < vVelocity.x) || !((double)vVelocity.x < 0.05) || !(-0.05f < vVelocity.y) || !((double)vVelocity.y < 0.05) || !(-0.05f < vVelocity.z) || !((double)vVelocity.z < 0.05))
		{
			fSpeedY = Mathf.Clamp(fSpeedY, 0.1f, 1f);
			GameObject obj = (GameObject)Object.Instantiate(oSplashVecWater, new Vector3(base.transform.position.x, watarSurfaceY + 0.03f, base.transform.position.z), Quaternion.identity);
			ParticleSystem oParticle = null;
			SplashParticleContoroller control = obj.GetComponentInChildren<SplashParticleContoroller>();
			oParticle = obj.GetComponentInChildren<ParticleSystem>();
			control.Target.transform.position = new Vector3(obj.transform.position.x + vVelocity.x, obj.transform.position.y + vVelocity.y, obj.transform.position.z + vVelocity.z);
			oParticle.transform.LookAt(control.Target.transform);
			float distance = (control.Target.transform.position - oParticle.transform.position).sqrMagnitude;
			fSpeedY = distance;
			fSpeedY = (oParticle.startSpeed = Mathf.Clamp(fSpeedY, 0.1f, 0.8f));
			ParticleSystem.EmissionModule emissionModule = oParticle.emission;
			emissionModule.rate = 200f * fSpeedY;
			oParticle.Play();
			Object.Destroy(obj, 2f);
		}
		yield break;
	}
}
