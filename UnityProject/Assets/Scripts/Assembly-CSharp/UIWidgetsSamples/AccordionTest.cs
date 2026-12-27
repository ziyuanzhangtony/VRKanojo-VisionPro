using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class AccordionTest : MonoBehaviour
	{
		[SerializeField]
		private Accordion TestAccordion;

		[SerializeField]
		private GameObject ToggleGameObject;

		public void Test()
		{
			AccordionItem item = TestAccordion.Items.Find((AccordionItem x) => x.ToggleObject == ToggleGameObject);
			TestAccordion.Open(item);
		}

		public void SimpleToggle()
		{
			AccordionItemComponent component = ToggleGameObject.GetComponent<AccordionItemComponent>();
			component.OnClick.Invoke();
		}
	}
}
