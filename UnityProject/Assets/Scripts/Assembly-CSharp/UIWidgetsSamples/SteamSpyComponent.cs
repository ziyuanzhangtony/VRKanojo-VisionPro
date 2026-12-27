using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class SteamSpyComponent : ListViewItem, IResizableItem
	{
		[SerializeField]
		public Text Name;

		[SerializeField]
		public Text ScoreRank;

		[SerializeField]
		public Text Owners;

		[SerializeField]
		public Text Players;

		[SerializeField]
		public Text PlayersIn2Week;

		[SerializeField]
		public Text TimeIn2Week;

		[SerializeField]
		public Text TooltipText;

		[SerializeField]
		[HideInInspector]
		public Image Flag;

		[HideInInspector]
		[SerializeField]
		public CountryFlag[] Flags;

		protected bool IsColorSetted;

		public GameObject[] ObjectsToResize
		{
			get
			{
				return new GameObject[6]
				{
					Name.transform.parent.gameObject,
					ScoreRank.transform.parent.gameObject,
					Owners.transform.parent.gameObject,
					Players.transform.parent.gameObject,
					PlayersIn2Week.transform.parent.gameObject,
					TimeIn2Week.transform.parent.gameObject
				};
			}
		}

		public void SetData(SteamSpyItem item)
		{
			Name.text = item.Name;
			TooltipText.text = item.Name;
			ScoreRank.text = ((item.ScoreRank != -1) ? item.ScoreRank.ToString() : string.Empty);
			Owners.text = item.Owners.ToString("N0") + "\n±" + item.OwnersVariance.ToString("N0");
			Players.text = item.Players.ToString("N0") + "\n±" + item.PlayersVariance.ToString("N0");
			PlayersIn2Week.text = item.PlayersIn2Week.ToString("N0") + "\n±" + item.PlayersIn2WeekVariance.ToString("N0");
			TimeIn2Week.text = Minutes2String(item.AverageTimeIn2Weeks) + "\n(" + Minutes2String(item.MedianTimeIn2Weeks) + ")";
		}

		private Sprite GetFlag(string country)
		{
			CountryFlag[] flags = Flags;
			foreach (CountryFlag countryFlag in flags)
			{
				if (countryFlag.Country == country)
				{
					return countryFlag.Flag;
				}
			}
			return null;
		}

		private string Minutes2String(int minutes)
		{
			return string.Format("{0:00}:{1:00}", minutes / 60, minutes % 60);
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Name.color = Color.white;
				ScoreRank.color = Color.white;
				Owners.color = Color.white;
				Players.color = Color.white;
				PlayersIn2Week.color = Color.white;
				TimeIn2Week.color = Color.white;
			}
			Name.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			ScoreRank.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Owners.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Players.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			PlayersIn2Week.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			TimeIn2Week.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
