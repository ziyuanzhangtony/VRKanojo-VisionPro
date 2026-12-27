using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public class GameScreenShot : MonoBehaviour
{
	[Button("Capture", "キャプチャー", new object[] { "" })]
	public int excuteCapture;

	[Button("CaptureEx", "Unityキャプチャー", new object[] { "" })]
	public int excuteCaptureEx;

	public bool capExMode;

	public Camera[] renderCam;

	public GameScreenShotAssist[] scriptGssAssist;

	public Texture texCapMark;

	public Vector2 texPosition = new Vector2(1152f, 688f);

	public int capRate = 1;

	private string savePath = string.Empty;

	public string CreateCaptureFileName()
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append(UserData.Create("cap"));
		stringBuilder.Append(DateTime.Now.Year.ToString("0000"));
		stringBuilder.Append(DateTime.Now.Month.ToString("00"));
		stringBuilder.Append(DateTime.Now.Day.ToString("00"));
		stringBuilder.Append(DateTime.Now.Hour.ToString("00"));
		stringBuilder.Append(DateTime.Now.Minute.ToString("00"));
		stringBuilder.Append(DateTime.Now.Second.ToString("00"));
		stringBuilder.Append(DateTime.Now.Millisecond.ToString("000"));
		stringBuilder.Append(".png");
		return stringBuilder.ToString();
	}

	public void Capture(string path = "")
	{
		if (!capExMode)
		{
			if (renderCam.Length == 0)
			{
				if (null == Camera.main)
				{
					return;
				}
				renderCam = new Camera[1];
				renderCam[0] = Camera.main;
			}
		}
		else if (scriptGssAssist.Length == 0)
		{
			return;
		}
		savePath = path;
		if (string.Empty == savePath)
		{
			savePath = CreateCaptureFileName();
		}
		StartCoroutine(CaptureFunc());
	}

	public void CaptureEx(string path = "")
	{
		savePath = path;
		if (string.Empty == savePath)
		{
			savePath = CreateCaptureFileName();
		}
		ScreenCapture.CaptureScreenshot(savePath, capRate);
	}

	private IEnumerator CaptureFunc()
	{
		yield return new WaitForEndOfFrame();
		float rate = ((capRate == 0) ? 1 : capRate);
		int width = (int)((float)Screen.width * rate);
		int height = (int)((float)Screen.height * rate);
		byte[] bytes = null;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
		if (!capExMode)
		{
			RenderTexture backRenderTexture = null;
			bool backEnableCam = false;
			int anti = ((QualitySettings.antiAliasing == 0) ? 1 : QualitySettings.antiAliasing);
			RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.Default, RenderTextureReadWrite.Default, anti);
			Graphics.SetRenderTarget(rt);
			GL.Clear(true, true, Color.black);
			Graphics.SetRenderTarget(null);
			Camera[] array = renderCam;
			foreach (Camera n in array)
			{
				if (!(null == n))
				{
					backEnableCam = n.enabled;
					n.enabled = true;
					backRenderTexture = n.targetTexture;
					Rect backRect = n.rect;
					n.targetTexture = rt;
					n.Render();
					n.targetTexture = backRenderTexture;
					n.rect = backRect;
					n.enabled = backEnableCam;
				}
			}
			if ((bool)texCapMark)
			{
				Graphics.SetRenderTarget(rt);
				float screenRate = (float)Screen.width / 1280f;
				Rect rect = new Rect(texPosition.x * screenRate, texPosition.y * screenRate, (float)texCapMark.width * screenRate, (float)texCapMark.height * screenRate);
				Graphics.DrawTexture(rect, texCapMark);
				Graphics.SetRenderTarget(null);
			}
			RenderTexture.active = rt;
			tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
			tex.Apply();
			RenderTexture.active = null;
			bytes = tex.EncodeToPNG();
			RenderTexture.ReleaseTemporary(rt);
		}
		else
		{
			int anti2 = ((QualitySettings.antiAliasing == 0) ? 1 : QualitySettings.antiAliasing);
			RenderTexture rt2 = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.Default, RenderTextureReadWrite.Default, anti2);
			Graphics.Blit(scriptGssAssist[0].rtCamera, rt2);
			for (int j = 1; j < scriptGssAssist.Length; j++)
			{
				Graphics.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), scriptGssAssist[j].rtCamera);
			}
			if ((bool)texCapMark)
			{
				float screenRate2 = (float)Screen.width / 1280f;
				Rect rect2 = new Rect(texPosition.x * screenRate2, texPosition.y * screenRate2, (float)texCapMark.width * screenRate2, (float)texCapMark.height * screenRate2);
				Graphics.DrawTexture(rect2, texCapMark);
			}
			RenderTexture.active = rt2;
			tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
			tex.Apply();
			RenderTexture.active = null;
			bytes = tex.EncodeToPNG();
			RenderTexture.ReleaseTemporary(rt2);
		}
		UnityEngine.Object.Destroy(tex);
		tex = null;
		File.WriteAllBytes(savePath, bytes);
	}
}
