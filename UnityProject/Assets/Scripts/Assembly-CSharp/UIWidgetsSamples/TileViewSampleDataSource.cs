using System.Linq;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(TileViewSample))]
	public class TileViewSampleDataSource : MonoBehaviour
	{
		private void Start()
		{
			TileViewSample component = GetComponent<TileViewSample>();
			component.Start();
			ObservableList<TileViewItemSample> dataSource = component.DataSource;
			dataSource.BeginUpdate();
			foreach (int item in Enumerable.Range(0, 40))
			{
				component.Add(new TileViewItemSample
				{
					Name = "Tile " + item,
					Capital = string.Empty,
					Area = Random.Range(10, 60),
					Population = Random.Range(100, 600)
				});
			}
			dataSource.EndUpdate();
		}
	}
}
