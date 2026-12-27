using UnityEngine;

namespace UIWidgets
{
	public abstract class ListViewIntComponentBase : ListViewItem
	{
		public abstract void SetData(int item);

		public abstract void Coloring(Color primary, Color background, float fadeDuration);
	}
}
