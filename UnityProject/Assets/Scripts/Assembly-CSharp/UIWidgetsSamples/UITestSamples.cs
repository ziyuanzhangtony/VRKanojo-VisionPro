using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class UITestSamples : MonoBehaviour
	{
		[SerializeField]
		private Sprite questionIcon;

		[SerializeField]
		private Sprite attentionIcon;

		[SerializeField]
		private Notify notifySimple;

		[SerializeField]
		private Notify notifyAutoHide;

		[SerializeField]
		private Dialog dialogSample;

		[SerializeField]
		private Dialog dialogSignIn;

		[SerializeField]
		private Dialog dialogTreeView;

		[SerializeField]
		private Popup popupSample;

		[SerializeField]
		private Popup popupModalSample;

		public void ShowNotifySticky()
		{
			notifySimple.Template().Show("Sticky Notification. Click on the × above to close.", 0f);
		}

		public void ShowNotifyStack()
		{
			notifySimple.Template().Show("Stack Notification 1.", 3f, null, null, null, null, NotifySequence.First);
			notifySimple.Template().Show("Stack Notification 2.", 3f, null, null, null, null, NotifySequence.First);
			notifySimple.Template().Show("Stack Notification 3.", 3f, null, null, null, null, NotifySequence.First);
		}

		public void ShowNotifyQueue()
		{
			notifySimple.Template().Show("Queue Notification 1.", 3f, null, null, null, null, NotifySequence.Last);
			notifySimple.Template().Show("Queue Notification 2.", 3f, null, null, null, null, NotifySequence.Last);
			notifySimple.Template().Show("Queue Notification 3.", 3f, null, null, null, null, NotifySequence.Last);
		}

		public void ShowNotifySequenceClear()
		{
			notifySimple.Template().Show("Stack Notification 1.", 3f, null, null, null, null, NotifySequence.First);
			notifySimple.Template().Show("Stack Notification 2.", 3f, null, null, null, null, NotifySequence.First);
			notifySimple.Template().Show("Stack Notification 3.", 3f, null, null, null, null, NotifySequence.First, 0.3f, true);
		}

		public void ShowNotifyAutohide()
		{
			notifyAutoHide.Template().Show("Achievement unlocked. Hide after 3 seconds.", 3f);
		}

		private bool CallShowNotifyAutohide()
		{
			ShowNotifyAutohide();
			return true;
		}

		public void ShowNotifyAutohideRotate()
		{
			notifyAutoHide.Template().Show(hideAnimation: Notify.AnimationRotate, message: "Achievement unlocked. Hide after 4 seconds.", customHideDelay: 4f);
		}

		public void ShowNotifyBlack()
		{
			notifyAutoHide.Template().Show(hideAnimation: Notify.AnimationCollapse, message: "Another Notification. Hide after 5 seconds or click on the × above to close.", customHideDelay: 5f, container: null, showAnimation: null, slideUpOnHide: false);
		}

		private bool ShowNotifyYes()
		{
			notifyAutoHide.Template().Show("Action on 'Yes' button click.", 3f);
			return true;
		}

		private bool ShowNotifyNo()
		{
			notifyAutoHide.Template().Show("Action on 'No' button click.", 3f);
			return true;
		}

		public void ShowDialogSimple()
		{
			Canvas component = Utilites.FindTopmostCanvas(base.transform).GetComponent<Canvas>();
			dialogSample.Template().Show(canvas: component, title: "Simple Dialog", message: "Simple dialog with only close button.", buttons: new DialogActions { 
			{
				"Close",
				Dialog.Close
			} }, focusButton: "Close");
		}

		public void ShowDialogInPosition()
		{
			Dialog dialog = dialogSample.Template();
			dialog.Show("Simple Dialog", "Simple dialog with only close button.", new DialogActions { 
			{
				"Close",
				() => Close(dialog)
			} }, "Close", dialog.transform.localPosition);
		}

		public bool Close(Dialog currentInstance)
		{
			return true;
		}

		private bool CallShowDialogSimple()
		{
			ShowDialogSimple();
			return true;
		}

		public void ShowDialogYesNoCancel()
		{
			dialogSample.Template().Show(icon: questionIcon, title: "Dialog Yes No Cancel", message: "Question?", buttons: new DialogActions
			{
				{ "Yes", ShowNotifyYes },
				{ "No", ShowNotifyNo },
				{
					"Cancel",
					Dialog.Close
				}
			}, focusButton: "Yes");
		}

		public void ShowDialogExtended()
		{
			dialogSample.Template().Show("Another Dialog", "Same template with another position and long text.\nChange\nheight\nto\nfit\ntext.", new DialogActions
			{
				{ "Show notification", CallShowNotifyAutohide },
				{ "Open simple dialog", CallShowDialogSimple },
				{
					"Close",
					Dialog.Close
				}
			}, "Show notification", new Vector3(40f, -40f, 0f));
		}

		public void ShowDialogModal()
		{
			dialogSample.Template().Show(modalColor: new Color(0f, 0f, 0f, 0.8f), title: "Modal Dialog", message: "Simple Modal Dialog.", buttons: new DialogActions { 
			{
				"Close",
				Dialog.Close
			} }, focusButton: "Close", position: null, icon: null, modal: true);
		}

		public void ShowDialogSignIn()
		{
			Dialog dialog = dialogSignIn.Template();
			DialogInputHelper helper = dialog.GetComponent<DialogInputHelper>();
			helper.Refresh();
			DialogActions buttons = new DialogActions
			{
				{
					"Sign in",
					() => SignInNotify(helper)
				},
				{
					"Cancel",
					Dialog.Close
				}
			};
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show("Sign into your Account", null, buttons, "Sign in", null, null, true, null, modalColor);
		}

		private bool SignInNotify(DialogInputHelper helper)
		{
			if (!helper.Validate())
			{
				return false;
			}
			string message = "Sign in.\nUsername: " + helper.Username.text + "\nPassword: <hidden>";
			notifyAutoHide.Template().Show(message, 3f);
			return true;
		}

		public void ShowDialogTreeView()
		{
			Dialog dialog = dialogTreeView.Template();
			DialogTreeViewInputHelper component = dialog.GetComponent<DialogTreeViewInputHelper>();
			DialogActions buttons = new DialogActions { 
			{
				"Close",
				Dialog.Close
			} };
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show("Dialog with TreeView", null, buttons, "Close", null, null, true, null, modalColor);
			component.Refresh();
		}

		public void ShowPopup()
		{
			popupSample.Template().Show("Simple Popup", "Simple Popup.");
		}

		public void ShowPopupModal()
		{
			Popup popup = popupModalSample.Template();
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			popup.Show("Modal Popup", "Alert text.", null, null, true, null, modalColor);
		}
	}
}
