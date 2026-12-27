using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConfirmationScene : MonoBehaviour
{
	[SerializeField]
	private Button Yes;

	[SerializeField]
	private Button No;

	[SerializeField]
	private Text Confirmation;

	public UnityAction YesAction { get; set; }

	public UnityAction NoAction { get; set; }

	public string ConfirmationString { get; set; }

	public Action Init { get; set; }

	public Action End { get; set; }

	private IEnumerator Start()
	{
		while (YesAction.IsNullOrEmpty() || NoAction.IsNullOrEmpty() || ConfirmationString == null)
		{
			yield return null;
		}
		Yes.onClick.AddListener(() =>
		{
			YesAction();
		});
		No.onClick.AddListener(() =>
		{
			NoAction();
		});
		Confirmation.text = ConfirmationString;
		Init.Call();
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		End.Call();
	}
}
