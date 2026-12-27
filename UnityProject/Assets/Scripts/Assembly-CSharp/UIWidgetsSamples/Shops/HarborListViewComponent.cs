using UIWidgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgetsSamples.Shops
{
	public class HarborListViewComponent : ListViewItem
	{
		[SerializeField]
		public Text Name;

		[SerializeField]
		public Text SellPrice;

		[SerializeField]
		public Text BuyPrice;

		[SerializeField]
		public Text AvailableBuyCount;

		[SerializeField]
		public Text AvailableSellCount;

		[SerializeField]
		private CenteredSlider Count;

		[SerializeField]
		public string AssetBundle_;

		[SerializeField]
		public string FileName_;

		public HarborOrderLine OrderLine;

		protected bool IsColorSetted;

		protected override void Start()
		{
			Count.OnValuesChange.AddListener(ChangeCount);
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

		public void SetData(HarborOrderLine orderLine)
		{
			OrderLine = orderLine;
			Name.text = OrderLine.Item.Name;
			AssetBundle_ = OrderLine.Item.AssetBundle_;
			FileName_ = OrderLine.Item.FileName_;
			BuyPrice.text = OrderLine.BuyPrice.ToString();
			SellPrice.text = OrderLine.SellPrice.ToString();
			AvailableBuyCount.text = OrderLine.BuyCount.ToString();
			AvailableSellCount.text = OrderLine.SellCount.ToString();
			Count.LimitMin = -OrderLine.SellCount;
			Count.LimitMax = OrderLine.BuyCount;
			Count.Value = OrderLine.Count;
		}

		private void ChangeCount(int value)
		{
			OrderLine.Count = value;
		}

		protected override void OnDestroy()
		{
			if (Count != null)
			{
				Count.OnValuesChange.RemoveListener(ChangeCount);
			}
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Name.color = Color.white;
				BuyPrice.color = Color.white;
				SellPrice.color = Color.white;
				AvailableBuyCount.color = Color.white;
				AvailableSellCount.color = Color.white;
				base.Background.color = Color.white;
			}
			Name.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			BuyPrice.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			SellPrice.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			AvailableBuyCount.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			AvailableSellCount.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
