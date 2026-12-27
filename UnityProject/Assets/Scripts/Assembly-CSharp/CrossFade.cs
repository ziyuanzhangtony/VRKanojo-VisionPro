using UnityEngine;

public class CrossFade : MonoBehaviour
{
	[Label("CrossFadeマテリアル")]
	public Material materiaEffect;

	[Label("フェード時間")]
	public float timeFade = 0.3f;

	[SerializeField]
	[Header("Debug表示")]
	private RenderTexture texBase;

	[SerializeField]
	[Range(0f, 1f)]
	private float alpha;

	[SerializeField]
	private bool enable;

	[SerializeField]
	[DisabledGroup("")]
	private float time;

	private bool end;

	private float timeCalc = 0.3f;

	private int _FadeTex;

	private int _Alpha;

	private void Awake()
	{
		_FadeTex = Shader.PropertyToID("_FadeTex");
		_Alpha = Shader.PropertyToID("_Alpha");
	}

	private void Start()
	{
		texBase = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
	}

	private void OnDestroy()
	{
		if ((bool)texBase)
		{
			texBase.Release();
		}
	}

	private void Update()
	{
		if (enable)
		{
			time = Mathf.Clamp(time + Time.deltaTime, 0f, timeCalc);
			if (time >= timeCalc)
			{
				end = true;
			}
			alpha = time / timeCalc;
		}
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dst)
	{
		if (texBase == null)
		{
			Graphics.Blit(src, dst);
			return;
		}
		if (!enable)
		{
			Graphics.Blit(src, texBase);
			Graphics.Blit(src, dst);
			return;
		}
		materiaEffect.SetTexture(_FadeTex, texBase);
		materiaEffect.SetFloat(_Alpha, alpha);
		Graphics.Blit(src, dst, materiaEffect);
		if (end)
		{
			enable = false;
		}
	}

	public void FadeStart(float _time = -1f)
	{
		enable = true;
		end = false;
		if (_time < 0f)
		{
			timeCalc = timeFade;
		}
		else
		{
			timeCalc = _time;
		}
		time = 0f;
		alpha = 0f;
	}
}
