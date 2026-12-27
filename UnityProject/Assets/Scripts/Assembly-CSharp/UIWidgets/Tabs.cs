using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Tabs")]
	public class Tabs : MonoBehaviour
	{
		[SerializeField]
		public Transform Container;

		[SerializeField]
		public Button DefaultTabButton;

		[SerializeField]
		public Button ActiveTabButton;

		[SerializeField]
		private Tab[] tabObjects = new Tab[0];

		[Tooltip("Tab name which will be active by default, if not specified will be opened first Tab.")]
		[SerializeField]
		public string DefaultTabName = string.Empty;

		[SerializeField]
		[Tooltip("If true does not deactivate hidden tabs.")]
		public bool KeepTabsActive;

		[SerializeField]
		public TabSelectEvent OnTabSelect = new TabSelectEvent();

		private List<Button> defaultButtons = new List<Button>();

		private List<Button> activeButtons = new List<Button>();

		private List<UnityAction> callbacks = new List<UnityAction>();

		public Tab[] TabObjects
		{
			get
			{
				return tabObjects;
			}
			set
			{
				tabObjects = value;
				UpdateButtons();
			}
		}

		public Tab SelectedTab { get; protected set; }

		public void Start()
		{
			if (Container == null)
			{
				throw new NullReferenceException("Container is null. Set object of type GameObject to Container.");
			}
			if (DefaultTabButton == null)
			{
				throw new NullReferenceException("DefaultTabButton is null. Set object of type GameObject to DefaultTabButton.");
			}
			if (ActiveTabButton == null)
			{
				throw new NullReferenceException("ActiveTabButton is null. Set object of type GameObject to ActiveTabButton.");
			}
			DefaultTabButton.gameObject.SetActive(false);
			ActiveTabButton.gameObject.SetActive(false);
			UpdateButtons();
		}

		private void UpdateButtons()
		{
			if (tabObjects.Length == 0)
			{
				throw new ArgumentException("TabObjects array is empty. Fill it.");
			}
			RemoveCallbacks();
			CreateButtons();
			AddCallbacks();
			if (DefaultTabName != string.Empty)
			{
				if (IsExistsTabName(DefaultTabName))
				{
					SelectTab(DefaultTabName);
					return;
				}
				Debug.LogWarning(string.Format("Tab with specified DefaultTabName \"{0}\" not found. Opened first Tab.", DefaultTabName), this);
				SelectTab(tabObjects[0].Name);
			}
			else
			{
				SelectTab(tabObjects[0].Name);
			}
		}

		private bool IsExistsTabName(string tabName)
		{
			return tabObjects.Any((Tab x) => x.Name == tabName);
		}

		private void AddCallback(Tab tab, int index)
		{
			string tabName = tab.Name;
			UnityAction item = () =>
			{
				SelectTab(tabName);
			};
			callbacks.Add(item);
			defaultButtons[index].onClick.AddListener(callbacks[index]);
		}

		private void AddCallbacks()
		{
			tabObjects.ForEach(AddCallback);
		}

		private void RemoveCallback(Tab tab, int index)
		{
			if (tab != null && index < callbacks.Count)
			{
				defaultButtons[index].onClick.RemoveListener(callbacks[index]);
			}
		}

		private void RemoveCallbacks()
		{
			if (callbacks.Count > 0)
			{
				tabObjects.ForEach(RemoveCallback);
				callbacks.Clear();
			}
		}

		private void OnDestroy()
		{
			RemoveCallbacks();
		}

		public void SelectTab(string tabName)
		{
			int num = Array.FindIndex(tabObjects, (Tab x) => x.Name == tabName);
			if (num == -1)
			{
				throw new ArgumentException(string.Format("Tab with name \"{0}\" not found.", tabName));
			}
			if (KeepTabsActive)
			{
				tabObjects[num].TabObject.transform.SetAsLastSibling();
			}
			else
			{
				tabObjects.ForEach(DeactivateTab);
				tabObjects[num].TabObject.SetActive(true);
			}
			defaultButtons.ForEach(ActivateButton);
			defaultButtons[num].gameObject.SetActive(false);
			activeButtons.ForEach(DeactivateButton);
			activeButtons[num].gameObject.SetActive(true);
			SelectedTab = tabObjects[num];
			OnTabSelect.Invoke(num);
		}

		private void DeactivateTab(Tab tab)
		{
			tab.TabObject.SetActive(false);
		}

		private void ActivateButton(Button button)
		{
			button.gameObject.SetActive(true);
		}

		private void DeactivateButton(Button button)
		{
			button.gameObject.SetActive(false);
		}

		private void CreateButtons()
		{
			if (tabObjects.Length > defaultButtons.Count)
			{
				for (int i = defaultButtons.Count; i < tabObjects.Length; i++)
				{
					Button button = UnityEngine.Object.Instantiate(DefaultTabButton);
					button.transform.SetParent(Container, false);
					defaultButtons.Add(button);
					Button button2 = UnityEngine.Object.Instantiate(ActiveTabButton);
					button2.transform.SetParent(Container, false);
					activeButtons.Add(button2);
				}
			}
			if (tabObjects.Length < defaultButtons.Count)
			{
				for (int num = defaultButtons.Count; num > tabObjects.Length; num--)
				{
					UnityEngine.Object.Destroy(defaultButtons[num]);
					UnityEngine.Object.Destroy(activeButtons[num]);
					defaultButtons.RemoveAt(num);
					activeButtons.RemoveAt(num);
				}
			}
			defaultButtons.ForEach(SetButtonName);
			activeButtons.ForEach(SetButtonName);
		}

		protected virtual void SetButtonName(Button button, int index)
		{
			TabButtonComponentBase component = button.GetComponent<TabButtonComponentBase>();
			if (component == null)
			{
				button.gameObject.SetActive(true);
				button.GetComponentInChildren<Text>().text = TabObjects[index].Name;
			}
			else
			{
				component.SetButtonData(TabObjects[index]);
			}
		}
	}
}
