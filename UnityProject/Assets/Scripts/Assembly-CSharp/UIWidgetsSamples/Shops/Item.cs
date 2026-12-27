using System.ComponentModel;
using UIWidgets;

namespace UIWidgetsSamples.Shops
{
	public class Item : INotifyPropertyChanged, IObservable
	{
		public string Name;

		public string AssetBundle_;

		public string FileName_;

		private int count;

		public int Count
		{
			get
			{
				return count;
			}
			set
			{
				if (count == -1)
				{
					Changed();
					return;
				}
				count = value;
				Changed();
			}
		}

		public event OnChange OnChange = () =>
		{
		};

		public event PropertyChangedEventHandler PropertyChanged = (object x, PropertyChangedEventArgs y) =>
		{
		};

		public Item(string name, string assetbundle, string filename, int count)
		{
			Name = name;
			AssetBundle_ = assetbundle;
			FileName_ = filename;
			Count = count;
		}

		private void Changed()
		{
			PropertyChanged(this, null);
			OnChange();
		}
	}
}
