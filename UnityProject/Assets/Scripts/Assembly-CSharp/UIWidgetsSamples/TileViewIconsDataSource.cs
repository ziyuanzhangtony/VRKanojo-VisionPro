using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(TileViewIcons))]
	public class TileViewIconsDataSource : MonoBehaviour
	{
		[SerializeField]
		private List<Sprite> icons;

		private void Start()
		{
			int max = icons.Count - 1;
			TileViewIcons component = GetComponent<TileViewIcons>();
			component.Start();
			ObservableList<ListViewIconsItemDescription> dataSource = component.DataSource;
			dataSource.BeginUpdate();
			foreach (int item in Enumerable.Range(0, 140))
			{
				component.Add(new ListViewIconsItemDescription
				{
					Name = "Tile " + item,
					Icon = ((icons.Count <= 0) ? null : icons[Random.Range(0, max)])
				});
			}
			dataSource.EndUpdate();
		}
	}
}
