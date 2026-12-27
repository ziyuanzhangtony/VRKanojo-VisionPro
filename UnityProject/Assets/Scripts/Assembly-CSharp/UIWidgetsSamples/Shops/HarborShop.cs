using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples.Shops
{
	public class HarborShop : MonoBehaviour
	{
		public Trader Harbor;

		[SerializeField]
		private HarborListView TradeView;

		[SerializeField]
		private Text TradeTotal;

		[SerializeField]
		private Button BuyButton;

		private Trader Player;

		[SerializeField]
		private Text PlayerMoney;

		[SerializeField]
		private Notify notify;

		private void Start()
		{
		}

		public void Init01()
		{
			Harbor = new Trader(false);
			Player = new Trader(false);
			Harbor.Money = -1;
			Harbor.PriceFactor = 1f;
			Harbor.Inventory.Clear();
		}

		public void Init02()
		{
			Player.Money = 5000;
			Player.PriceFactor = 0.5f;
			Player.Inventory.Clear();
			List<Item> list = new List<Item>();
			list.Add(new Item("Wood", string.Empty, string.Empty, 50));
			list.Add(new Item("Cocoa", string.Empty, string.Empty, 100));
			list.Add(new Item("Metal", string.Empty, string.Empty, 20));
			list.Add(new Item("Sugar", string.Empty, string.Empty, 10));
			List<Item> items = list;
			Player.Inventory.AddRange(items);
			BuyButton.onClick.AddListener(Trade);
			Harbor.OnItemsChange += UpdateTraderItems;
			Player.OnItemsChange += UpdateTraderItems;
			Player.OnMoneyChange += UpdatePlayerMoneyInfo;
			UpdateTraderItems();
			UpdatePlayerMoneyInfo();
		}

		public void UpdateTotal()
		{
			HarborOrder harborOrder = new HarborOrder(TradeView.DataSource);
			TradeTotal.text = harborOrder.Total().ToString();
		}

		private ObservableList<HarborOrderLine> CreateOrderLines(Trader harbor, Trader player)
		{
			return harbor.Inventory.Convert((Item item) =>
			{
				Item item2 = player.Inventory.Find((Item x) => x.Name == item.Name);
				return new HarborOrderLine(item, Prices.GetPrice(item, harbor.PriceFactor), Prices.GetPrice(item, player.PriceFactor), item.Count, (item2 != null) ? item2.Count : 0);
			});
		}

		private void UpdateTraderItems()
		{
			TradeView.DataSource = CreateOrderLines(Harbor, Player);
		}

		private void UpdatePlayerMoneyInfo()
		{
			PlayerMoney.text = Player.Money.ToString();
		}

		private void Trade()
		{
			HarborOrder harborOrder = new HarborOrder(TradeView.DataSource);
			if (Player.CanBuy(harborOrder))
			{
				Harbor.Sell(harborOrder);
				Player.Buy(harborOrder);
			}
			else
			{
				string message = string.Format("Not enough money to buy items. Available: {0}; Required: {1}", Player.Money, harborOrder.Total());
				notify.Template().Show(message, 3f, null, null, null, null, NotifySequence.First, 0.3f, true);
			}
		}

		private void OnDestroy()
		{
			if (BuyButton != null)
			{
				BuyButton.onClick.RemoveListener(Trade);
			}
			if (Harbor != null)
			{
				Harbor.OnItemsChange -= UpdateTraderItems;
			}
			if (Player != null)
			{
				Player.OnItemsChange -= UpdateTraderItems;
				Player.OnMoneyChange -= UpdatePlayerMoneyInfo;
			}
		}

		public void OnSelected(ListViewItem value_)
		{
			HarborListViewComponent component = value_.GetComponent<HarborListViewComponent>();
			if (!component)
			{
			}
		}
	}
}
