using System;
using System.Linq;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class ChatView : ListViewCustomHeight<ChatLineComponent, ChatLine>
	{
		private ObservableList<ChatLine> fullDataSource;

		private Func<ChatLine, bool> filter;

		private bool isStarted;

		[SerializeField]
		private ChatView SomeChatView;

		public ObservableList<ChatLine> FullDataSource
		{
			get
			{
				return fullDataSource;
			}
			set
			{
				if (fullDataSource != null)
				{
					fullDataSource.OnChange -= UpdateDataSource;
				}
				fullDataSource = value;
				if (fullDataSource != null)
				{
					fullDataSource.OnChange += UpdateDataSource;
				}
				UpdateDataSource();
			}
		}

		public Func<ChatLine, bool> Filter
		{
			get
			{
				return filter;
			}
			set
			{
				filter = value;
				UpdateDataSource();
			}
		}

		protected override void SetData(ChatLineComponent component, ChatLine item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ChatLineComponent component)
		{
		}

		protected override void SelectColoring(ChatLineComponent component)
		{
		}

		protected override void DefaultColoring(ChatLineComponent component)
		{
		}

		private void UpdateDataSource()
		{
			DataSource.BeginUpdate();
			DataSource.Clear();
			if (filter != null)
			{
				DataSource.AddRange(FullDataSource.Where(Filter));
			}
			else
			{
				DataSource.AddRange(FullDataSource);
			}
			DataSource.EndUpdate();
		}

		public override void Start()
		{
			if (!isStarted)
			{
				isStarted = true;
				base.Start();
				if (fullDataSource == null)
				{
					fullDataSource = new ObservableList<ChatLine>();
					fullDataSource.AddRange(DataSource);
					fullDataSource.OnChange += UpdateDataSource;
					UpdateDataSource();
				}
			}
		}

		public void UsingListView()
		{
			SomeChatView.FullDataSource.Add(new ChatLine
			{
				UserName = "some name",
				Message = "message",
				Time = DateTime.Now,
				Type = ChatLineType.User
			});
			SomeChatView.Filter = (ChatLine x) => x.UserName == "some name";
		}
	}
}
