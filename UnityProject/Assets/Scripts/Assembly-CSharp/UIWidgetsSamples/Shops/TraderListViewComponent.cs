using UIWidgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgetsSamples.Shops
{
	public class TraderListViewComponent : ListViewItem
	{
		[SerializeField]
		public Text Name;

		[SerializeField]
		public Text Price;

		[SerializeField]
		public Text AvailableCount;

		[SerializeField]
		private Spinner Count;

		private JRPGOrderLine OrderLine;

		protected bool IsColorSetted;

		protected override void Start()
		{
			Count.onValueChangeInt.AddListener(ChangeCount);
			base.Start();
		}

		public override void OnMove(AxisEventData eventData)
		{
			switch (eventData.moveDir)
			{
			case MoveDirection.Left:
				Count.Value--;
				break;
			case MoveDirection.Right:
				Count.Value++;
				break;
			default:
				base.OnMove(eventData);
				break;
			}
		}

		public void SetData(JRPGOrderLine orderLine)
		{
			OrderLine = orderLine;
			Name.text = OrderLine.Item.Name;
			Price.text = OrderLine.Price.ToString();
			AvailableCount.text = ((OrderLine.Item.Count != -1) ? OrderLine.Item.Count.ToString() : "∞");
			Count.Min = 0;
			Count.Max = ((OrderLine.Item.Count != -1) ? OrderLine.Item.Count : 9999);
			Count.Value = OrderLine.Count;
		}

		private void ChangeCount(int count)
		{
			OrderLine.Count = count;
		}

		protected override void OnDestroy()
		{
			if (Count != null)
			{
				Count.onValueChangeInt.RemoveListener(ChangeCount);
			}
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Name.color = Color.white;
				Price.color = Color.white;
				AvailableCount.color = Color.white;
				base.Background.color = Color.white;
			}
			Name.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Price.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			AvailableCount.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
