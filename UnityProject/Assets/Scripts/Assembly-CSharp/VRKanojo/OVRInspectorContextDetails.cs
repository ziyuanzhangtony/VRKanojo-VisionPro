using UnityEngine;

namespace VRKanojo
{
	internal class OVRInspectorContextDetails
	{
		public IOVRInspectorContext context;

		public int subContext;

		public GameObject panel;

		public OVRInspectorContextDetails(IOVRInspectorContext context, int subContext)
		{
			this.context = context;
			this.subContext = subContext;
			panel = null;
		}

		public OVRInspectorContextDetails(GameObject panel)
		{
			context = null;
			this.panel = panel;
		}

		public string GetName()
		{
			if (context != null)
			{
				return context.GetName(subContext);
			}
			return panel.gameObject.name;
		}

		public void SetContextActive(OVRInspector inspector, bool active)
		{
			if (panel != null)
			{
				panel.gameObject.SetActive(active);
			}
			if (context != null)
			{
				context.SetContextActive(inspector, subContext, active);
			}
		}

		public void BuildUI(OVRInspector inspector)
		{
			if (context != null)
			{
				context.BuildUI(inspector, subContext);
			}
		}

		public bool GoesLastOnMenu()
		{
			return (bool)panel && panel.CompareTag("listlast");
		}
	}
}
