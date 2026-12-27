using UnityEngine;

public class EyeLookMaterialControll : MonoBehaviour
{
	public EyeLookCalc script;

	public int InsideWait;

	public int OutsideWait;

	public int UpWait;

	public int DownWait;

	public float InsideLimit;

	public float OutsideLimit;

	public float UpLimit;

	public float DownLimit;

	public EYE_LR eyeLR;

	public Rect Limit;

	public Rect rect;

	private Material _material;

	private int textureWidth;

	private int textureHeight;

	private Vector2 offset;

	private Vector2 scale;

	private void Start()
	{
		_material = GetComponent<Renderer>().material;
		Texture mainTexture = _material.mainTexture;
		textureWidth = mainTexture.width;
		textureHeight = mainTexture.height;
		float num = 0f;
		rect.y = num;
		rect.x = num;
		rect.width = textureWidth;
		rect.height = textureHeight;
		offset = default(Vector2);
		scale = default(Vector2);
		Debug.Log(textureWidth + "/" + textureHeight);
	}

	private void Update()
	{
		rect.x = Mathf.Lerp(InsideWait, OutsideWait, Mathf.InverseLerp(-1f, 1f, script.GetAngleHRate(eyeLR)));
		rect.y = Mathf.Lerp(DownWait, UpWait, Mathf.InverseLerp(-1f, 1f, script.GetAngleVRate()));
		offset = new Vector2(Mathf.Clamp(rect.x / (float)textureWidth, InsideLimit, OutsideLimit), Mathf.Clamp(rect.y / (float)textureHeight, UpLimit, DownLimit));
		scale = new Vector2(rect.width / (float)textureWidth, rect.height / (float)textureHeight);
		_material.SetTextureOffset("_MainTex", offset);
		_material.SetTextureScale("_MainTex", scale);
	}

	public Vector2 GetEyeTexOffset()
	{
		return offset;
	}

	public Vector2 GetEyeTexScale()
	{
		return scale;
	}
}
