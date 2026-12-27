using System.Collections.Generic;
using IllusionUtility.GetUtility;
using UnityEngine;

public class HParticleCtrl
{
	public class ParticleInfo
	{
		public string assetPath;

		public string file;

		public int numParent;

		public string nameParent;

		public Vector3 pos;

		public Vector3 rot;

		public ParticleSystem particle;
	}

	private List<ParticleInfo> lstParticle = new List<ParticleInfo>();

	public bool Init(string _strAssetFolderPath, GameObject _objFemaleBody)
	{
		string text = GlobalMethod.LoadAllListText(_strAssetFolderPath, "h_particle");
		if (text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			ParticleInfo particleInfo = new ParticleInfo();
			particleInfo.assetPath = data[i, 0];
			particleInfo.file = data[i, 1];
			particleInfo.numParent = int.Parse(data[i, 2]);
			particleInfo.nameParent = data[i, 3];
			particleInfo.pos = new Vector3(float.Parse(data[i, 4]), float.Parse(data[i, 5]), float.Parse(data[i, 6]));
			particleInfo.rot = new Vector3(float.Parse(data[i, 7]), float.Parse(data[i, 8]), float.Parse(data[i, 9]));
			lstParticle.Add(particleInfo);
		}
		Load(_objFemaleBody, 1);
		return true;
	}

	public bool Load(GameObject _objBody, int _sex)
	{
		if (_objBody == null)
		{
			return false;
		}
		for (int i = 0; i < lstParticle.Count; i++)
		{
			ParticleInfo particleInfo = lstParticle[i];
			if (particleInfo.numParent != _sex || (bool)particleInfo.particle)
			{
				continue;
			}
			GameObject gameObject = CommonLib.LoadAsset<GameObject>(particleInfo.assetPath, particleInfo.file, true, string.Empty);
			if (!(gameObject == null))
			{
				particleInfo.particle = gameObject.GetComponent<ParticleSystem>();
				GameObject gameObject2 = _objBody.transform.FindLoop(particleInfo.nameParent);
				if (!(gameObject2 == null))
				{
					gameObject.transform.parent = gameObject2.transform;
					gameObject.transform.localPosition = particleInfo.pos;
					gameObject.transform.localRotation = Quaternion.Euler(particleInfo.rot);
					gameObject.transform.localScale = Vector3.one;
				}
			}
		}
		return true;
	}

	public bool ReleaseObject(int _sex)
	{
		for (int i = 0; i < lstParticle.Count; i++)
		{
			if (lstParticle[i] != null && lstParticle[i].numParent == _sex)
			{
				Object.Destroy(lstParticle[i].particle);
				lstParticle[i].particle = null;
			}
		}
		return true;
	}

	public bool Play(int _particle)
	{
		if (lstParticle.Count <= _particle)
		{
			return false;
		}
		if (lstParticle[_particle].particle == null)
		{
			return false;
		}
		lstParticle[_particle].particle.Simulate(0f);
		lstParticle[_particle].particle.Play();
		return true;
	}

	public bool IsPlaying(int _particle)
	{
		if (lstParticle.Count <= _particle)
		{
			return false;
		}
		if (lstParticle[_particle].particle == null)
		{
			return false;
		}
		return lstParticle[_particle].particle.isPlaying;
	}
}
