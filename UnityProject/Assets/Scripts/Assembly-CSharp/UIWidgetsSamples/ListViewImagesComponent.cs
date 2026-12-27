using System.Collections;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class ListViewImagesComponent : ListViewItem
	{
		[SerializeField]
		public Text Url;

		[SerializeField]
		public RawImage Image;

		[SerializeField]
		protected LayoutElement ImageLayoutElement;

		protected ListViewImagesItem Item;

		protected static Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

		protected bool IsLoading;

		protected IEnumerator loadCorutine;

		protected override void OnEnable()
		{
			base.OnEnable();
			if (!IsLoading && Image.texture == null && Item != null && Item.Url != string.Empty)
			{
				loadCorutine = Load();
				StartCoroutine(loadCorutine);
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (IsLoading)
			{
				IsLoading = false;
				StopCoroutine(loadCorutine);
			}
		}

		public void SetData(ListViewImagesItem item)
		{
			Item = item;
			Url.text = ((!(Item.Url != string.Empty)) ? "No image" : Item.Url);
			if (Cache.ContainsKey(Item.Url))
			{
				SetImage();
				return;
			}
			Image.texture = null;
			ImageLayoutElement.preferredHeight = -1f;
			ImageLayoutElement.preferredWidth = -1f;
			if (Item.Url != string.Empty && Item.Url != null)
			{
				Image.color = Color.white;
				ImageLayoutElement.minHeight = 100f;
				ImageLayoutElement.minWidth = 100f;
				loadCorutine = Load();
				StartCoroutine(loadCorutine);
			}
			else
			{
				Image.color = Color.clear;
				ImageLayoutElement.minHeight = -1f;
				ImageLayoutElement.minWidth = -1f;
			}
		}

		private void SetImage()
		{
			Image.color = Color.white;
			Image.texture = Cache[Item.Url];
			ImageLayoutElement.preferredHeight = Cache[Item.Url].height;
			ImageLayoutElement.preferredWidth = Cache[Item.Url].width;
		}

		private IEnumerator Load()
		{
			IsLoading = true;
			string url = Item.Url;
			yield return null;
			WWW www = new WWW(url);
			yield return www;
			if (!Cache.ContainsKey(url))
			{
				Cache.Add(url, www.texture);
			}
			if (Cache.ContainsKey(Item.Url))
			{
				SetImage();
			}
			IsLoading = false;
		}
	}
}
