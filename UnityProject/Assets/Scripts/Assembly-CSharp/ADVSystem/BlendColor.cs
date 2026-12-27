using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ADVSystem
{
	public class BlendColor : BaseMeshEffect
	{
		public enum BlendMode
		{
			Multiply = 0,
			Additive = 1,
			Subtractive = 2,
			Override = 3
		}

		public BlendMode blendMode;

		public Color color = Color.white;

		public override void ModifyMesh(VertexHelper vh)
		{
			if (!IsActive())
			{
				return;
			}
			List<UIVertex> list = ListPool<UIVertex>.Get();
			vh.GetUIVertexStream(list);
			for (int i = 0; i < list.Count; i++)
			{
				UIVertex value = list[i];
				byte a = value.color.a;
				switch (blendMode)
				{
				case BlendMode.Multiply:
					value.color *= color;
					break;
				case BlendMode.Additive:
					value.color += color;
					break;
				case BlendMode.Subtractive:
					value.color -= color;
					break;
				case BlendMode.Override:
					value.color = color;
					break;
				}
				value.color.a = a;
				list[i] = value;
			}
			vh.Clear();
			vh.AddUIVertexTriangleStream(list);
			ListPool<UIVertex>.Release(list);
		}

		public void Refresh()
		{
			if ((bool)base.graphic)
			{
				base.graphic.SetVerticesDirty();
			}
		}
	}
}
