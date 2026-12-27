using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[ExecuteInEditMode]
	public class MultipleConnector : ConnectorBase
	{
		[SerializeField]
		private List<ConnectorLine> connectorLines;

		protected ObservableList<ConnectorLine> lines;

		protected List<TransformListener> listeners = new List<TransformListener>();

		public ObservableList<ConnectorLine> Lines
		{
			get
			{
				if (lines == null)
				{
					lines = ((connectorLines == null) ? new ObservableList<ConnectorLine>() : new ObservableList<ConnectorLine>(connectorLines));
					lines.OnChange += LinesChanged;
				}
				return lines;
			}
			set
			{
				if (lines != null)
				{
					lines.OnChange -= LinesChanged;
				}
				lines = value;
				if (lines != null)
				{
					lines.OnChange += LinesChanged;
				}
				LinesChanged();
			}
		}

		protected override void Start()
		{
			base.Start();
			if (lines != null)
			{
				lines.OnChange -= LinesChanged;
			}
			lines = ((connectorLines == null) ? new ObservableList<ConnectorLine>() : new ObservableList<ConnectorLine>(connectorLines));
			lines.OnChange += LinesChanged;
			LinesChanged();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			LinesChanged();
		}

		protected override void OnDestroy()
		{
			RemoveListeners();
			base.OnDestroy();
		}

		protected virtual void LinesChanged()
		{
			RemoveListeners();
			AddListeners();
			SetVerticesDirty();
		}

		protected virtual void RemoveListeners()
		{
			listeners.ForEach((TransformListener x) =>
			{
				if (x != null)
				{
					x.OnTransformChanged.RemoveListener(SetVerticesDirty);
				}
			});
			listeners.Clear();
		}

		protected virtual void AddListeners()
		{
			Lines.ForEach((ConnectorLine x) =>
			{
				if (x.Target != null)
				{
					TransformListener transformListener = x.Target.GetComponent<TransformListener>();
					if (transformListener == null)
					{
						transformListener = x.Target.gameObject.AddComponent<TransformListener>();
					}
					transformListener.OnTransformChanged.AddListener(SetVerticesDirty);
					listeners.Add(transformListener);
				}
			});
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			int num = 0;
			vh.Clear();
			foreach (ConnectorLine item in (IEnumerable<ConnectorLine>)Lines)
			{
				num += AddLine(base.rectTransform, item, vh, num);
			}
		}
	}
}
