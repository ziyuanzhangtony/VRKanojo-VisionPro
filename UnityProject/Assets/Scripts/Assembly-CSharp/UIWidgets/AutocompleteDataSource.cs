using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	[RequireComponent(typeof(Autocomplete))]
	[AddComponentMenu("UI/UIWidgets/AutocompleteDataSource")]
	public class AutocompleteDataSource : MonoBehaviour
	{
		[SerializeField]
		private TextAsset file;

		[SerializeField]
		public List<string> CommentsStartWith = new List<string> { "#", "//" };

		private bool isStarted;

		public TextAsset File
		{
			get
			{
				return file;
			}
			set
			{
				file = value;
				if (file != null)
				{
					SetDataSource(file);
				}
			}
		}

		public virtual void Start()
		{
			if (!isStarted)
			{
				isStarted = true;
				File = file;
			}
		}

		public virtual void SetDataSource(TextAsset sourceFile)
		{
			if (!(file == null))
			{
				IEnumerable<string> source = from x in sourceFile.text.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None).Select(StringTrimEnd)
					where x != string.Empty
					select x;
				if (CommentsStartWith.Count > 0)
				{
					source = source.Where(NotComment);
				}
				GetComponent<Autocomplete>().DataSource = source.ToList();
			}
		}

		protected string StringTrimEnd(string str)
		{
			return str.TrimEnd();
		}

		protected virtual bool NotComment(string str)
		{
			return !CommentsStartWith.Any(str.StartsWith);
		}
	}
}
