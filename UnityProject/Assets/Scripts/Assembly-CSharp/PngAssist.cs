using System;
using System.IO;
using IllusionUtility.GetUtility;
using UnityEngine;

public static class PngAssist
{
	public static bool CheckPngData(Stream st, ref long size, bool skip)
	{
		if (st == null)
		{
			return false;
		}
		size = 0L;
		long position = st.Position;
		byte[] array = new byte[8];
		byte[] array2 = new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 };
		st.Read(array, 0, 8);
		for (int i = 0; i < 8; i++)
		{
			if (array[i] != array2[i])
			{
				st.Seek(0L, SeekOrigin.Begin);
				return false;
			}
		}
		int num = 0;
		int num2 = 0;
		bool flag = true;
		while (flag)
		{
			byte[] array3 = new byte[4];
			st.Read(array3, 0, 4);
			Array.Reverse(array3);
			num = BitConverter.ToInt32(array3, 0);
			byte[] array4 = new byte[4];
			st.Read(array4, 0, 4);
			num2 = BitConverter.ToInt32(array4, 0);
			if (num2 == 1145980233)
			{
				flag = false;
			}
			st.Seek(num + 4, SeekOrigin.Current);
		}
		size = st.Position - position;
		if (!skip)
		{
			st.Seek(position, SeekOrigin.Begin);
		}
		return true;
	}

	public static bool CheckPngData(BinaryReader reader, ref long size, bool skip)
	{
		if (reader == null)
		{
			return false;
		}
		return CheckPngData(reader.BaseStream, ref size, skip);
	}

	public static bool CheckPngData(byte[] data, ref long size)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			memoryStream.Write(data, 0, data.Length);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return CheckPngData(memoryStream, ref size, false);
		}
	}

	public static byte[] LoadPngData(string fullpath)
	{
		using (FileStream input = new FileStream(fullpath, FileMode.Open, FileAccess.Read))
		{
			using (BinaryReader reader = new BinaryReader(input))
			{
				return LoadPngData(reader);
			}
		}
	}

	public static byte[] LoadPngData(BinaryReader reader)
	{
		if (reader == null)
		{
			return null;
		}
		long size = 0L;
		CheckPngData(reader.BaseStream, ref size, false);
		if (size == 0L)
		{
			return null;
		}
		return reader.ReadBytes((int)size);
	}

	public static Sprite LoadSpriteFromFile(string path, int width, int height, Vector2 pivot)
	{
		if (!File.Exists(path))
		{
			return null;
		}
		using (FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read))
		{
			using (BinaryReader binaryReader = new BinaryReader(input))
			{
				byte[] data = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
				Texture2D texture2D = new Texture2D(width, height);
				if (null == texture2D)
				{
					return null;
				}
				texture2D.LoadImage(data);
				if (width == 0 || height == 0)
				{
					width = texture2D.width;
					height = texture2D.height;
				}
				return Sprite.Create(texture2D, new Rect(0f, 0f, width, height), pivot);
			}
		}
	}

	public static Sprite LoadSpriteFromAssetBundle(string assetBundleName, string assetName, int width, int height, Vector2 pivot)
	{
		TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(assetBundleName, assetName, false, string.Empty);
		AssetBundleManager.UnloadAssetBundle(assetBundleName);
		Texture2D texture2D = new Texture2D(width, height);
		if (null == texture2D)
		{
			return null;
		}
		texture2D.LoadImage(textAsset.bytes);
		if (width == 0 || height == 0)
		{
			width = texture2D.width;
			height = texture2D.height;
		}
		return Sprite.Create(texture2D, new Rect(0f, 0f, width, height), pivot);
	}

	public static Texture2D ChangeTextureFromByte(byte[] data, int width = 0, int height = 0)
	{
		Texture2D texture2D = new Texture2D(width, height);
		if (null == texture2D)
		{
			return null;
		}
		texture2D.LoadImage(data);
		return texture2D;
	}

	public static void SavePng(BinaryWriter writer, int createW = 252, int createH = 352, float renderRate = 1f)
	{
		byte[] pngData = null;
		if (createW == 0 || createH == 0)
		{
			createW = 252;
			createH = 352;
			Debug.LogWarning("作成する幅高さに０が入っている!");
		}
		CreatePng(ref pngData, createW, createH, renderRate);
		if (pngData != null)
		{
			writer.Write(pngData);
			pngData = null;
		}
	}

	public static void CreatePng(ref byte[] pngData, int createW = 252, int createH = 352, float renderRate = 1f)
	{
		if (createW == 0 || createH == 0)
		{
			createW = 252;
			createH = 352;
			Debug.LogWarning("作成する幅高さに０が入っている!");
		}
		GameObject gameObject = GameObject.FindGameObjectWithTag("SpriteTop");
		if (null == gameObject)
		{
			return;
		}
		Vector2 screenSize = ScreenInfo.GetScreenSize();
		float screenRate = ScreenInfo.GetScreenRate();
		float screenCorrectY = ScreenInfo.GetScreenCorrectY();
		float num = 720f * screenRate / screenSize.y;
		int num2 = 504;
		int num3 = 704;
		int num4 = (int)((float)num2 * renderRate);
		int num5 = (int)((float)num3 * renderRate);
		RenderTexture renderTexture = null;
		RenderTexture renderTexture2 = null;
		renderTexture2 = ((QualitySettings.antiAliasing != 0) ? RenderTexture.GetTemporary((int)(1280f * renderRate / num), (int)(720f * renderRate / num), 24, RenderTextureFormat.Default, RenderTextureReadWrite.Default, QualitySettings.antiAliasing) : RenderTexture.GetTemporary((int)(1280f * renderRate / num), (int)(720f * renderRate / num), 24));
		GameObject gameObject2 = gameObject.transform.FindLoop("BackSpCam");
		if ((bool)gameObject2)
		{
			Camera component = gameObject2.GetComponent<Camera>();
			if ((bool)component)
			{
				component.targetTexture = renderTexture2;
				component.Render();
				component.targetTexture = null;
			}
		}
		if ((bool)Camera.main)
		{
			Camera main = Camera.main;
			renderTexture = main.targetTexture;
			Rect rect = main.rect;
			main.targetTexture = renderTexture2;
			main.Render();
			main.targetTexture = renderTexture;
			main.rect = rect;
		}
		GameObject gameObject3 = gameObject.transform.FindLoop("FrontSpCam");
		if ((bool)gameObject3)
		{
			Camera component2 = gameObject3.GetComponent<Camera>();
			if ((bool)component2)
			{
				component2.targetTexture = renderTexture2;
				component2.Render();
				component2.targetTexture = null;
			}
		}
		Texture2D texture2D = new Texture2D(num4, num5, TextureFormat.RGB24, false, true);
		RenderTexture.active = renderTexture2;
		float x = 388f * renderRate + (1280f / num - 1280f) * 0.5f * renderRate;
		float y = 8f * renderRate + screenCorrectY / screenRate * renderRate;
		texture2D.ReadPixels(new Rect(x, y, num4, num5), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		RenderTexture.ReleaseTemporary(renderTexture2);
		if (num4 != createW || num5 != createH)
		{
			TextureScale.Bilinear(texture2D, createW, createH);
		}
		pngData = texture2D.EncodeToPNG();
		UnityEngine.Object.Destroy(texture2D);
		texture2D = null;
	}

	public static void CreatePngScreen(ref byte[] pngData, int createW, int createH)
	{
		Vector2 screenSize = ScreenInfo.GetScreenSize();
		int num = (int)screenSize.x;
		int num2 = (int)screenSize.y;
		Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGB24, false);
		RenderTexture renderTexture = null;
		RenderTexture renderTexture2 = null;
		renderTexture2 = ((QualitySettings.antiAliasing != 0) ? RenderTexture.GetTemporary(num, num2, 24, RenderTextureFormat.Default, RenderTextureReadWrite.Default, QualitySettings.antiAliasing) : RenderTexture.GetTemporary(num, num2, 24));
		if ((bool)Camera.main)
		{
			Camera main = Camera.main;
			renderTexture = main.targetTexture;
			Rect rect = main.rect;
			main.targetTexture = renderTexture2;
			main.Render();
			main.targetTexture = renderTexture;
			main.rect = rect;
		}
		RenderTexture.active = renderTexture2;
		texture2D.ReadPixels(new Rect(0f, 0f, num, num2), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		RenderTexture.ReleaseTemporary(renderTexture2);
		TextureScale.Bilinear(texture2D, createW, createH);
		pngData = texture2D.EncodeToPNG();
		UnityEngine.Object.Destroy(texture2D);
		texture2D = null;
	}

	public static Sprite LoadSpriteFromFile(string path)
	{
		using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
		{
			long size = 0L;
			CheckPngData(fileStream, ref size, false);
			if (size == 0L)
			{
				return null;
			}
			using (BinaryReader binaryReader = new BinaryReader(fileStream))
			{
				byte[] data = binaryReader.ReadBytes((int)size);
				int width = 0;
				int height = 0;
				Texture2D texture2D = ChangeTextureFromPngByte(data, ref width, ref height);
				if (null == texture2D)
				{
					return null;
				}
				return Sprite.Create(texture2D, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f));
			}
		}
	}

	public static Texture2D ChangeTextureFromPngByte(byte[] data, ref int width, ref int height)
	{
		Texture2D texture2D = new Texture2D(width, height);
		if (null == texture2D)
		{
			return null;
		}
		texture2D.LoadImage(data);
		width = texture2D.width;
		height = texture2D.height;
		return texture2D;
	}

	public static Texture2D LoadTexture(string _path)
	{
		using (FileStream fileStream = new FileStream(_path, FileMode.Open, FileAccess.Read))
		{
			long size = 0L;
			CheckPngData(fileStream, ref size, false);
			if (size == 0L)
			{
				return null;
			}
			using (BinaryReader binaryReader = new BinaryReader(fileStream))
			{
				byte[] data = binaryReader.ReadBytes((int)size);
				int width = 0;
				int height = 0;
				return ChangeTextureFromPngByte(data, ref width, ref height);
			}
		}
	}
}
