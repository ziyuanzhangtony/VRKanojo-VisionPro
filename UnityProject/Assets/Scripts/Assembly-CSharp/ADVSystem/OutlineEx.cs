using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ADVSystem
{
	public class OutlineEx : Outline
	{
		[Range(16f, 36f)]
		[Tooltip("描画回数")]
		public int copyCount = 16;

		public override void ModifyMesh(VertexHelper vh)
		{
			if (IsActive())
			{
				List<UIVertex> list = ListPool<UIVertex>.Get();
				vh.GetUIVertexStream(list);
				int start = 0;
				int count = list.Count;
				for (int i = 0; i < copyCount; i++)
				{
					float x = Mathf.Sin((float)Math.PI * 2f * (float)i / (float)copyCount) * base.effectDistance.x;
					float y = Mathf.Cos((float)Math.PI * 2f * (float)i / (float)copyCount) * base.effectDistance.y;
					ApplyShadow(list, base.effectColor, start, list.Count, x, y);
					start = count;
					count = list.Count;
				}
				vh.Clear();
				vh.AddUIVertexTriangleStream(list);
				ListPool<UIVertex>.Release(list);
			}
		}
	}
}
