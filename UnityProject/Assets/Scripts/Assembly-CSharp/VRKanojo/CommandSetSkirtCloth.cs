using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class CommandSetSkirtCloth : InteractiveCommand
	{
		public static string tag = "set skirt cloth";

		private ClothControl ClothControl_;

		private Vector3 beforeExternal_ = Vector3.zero;

		private Vector3 beforeRandom_ = Vector3.zero;

		public string Tag
		{
			get
			{
				return tag;
			}
		}

		public bool IsBefore
		{
			get
			{
				return false;
			}
		}

		public IEnumerator SetExternal(Vector3 before_, Vector3 after_, float startTime_)
		{
			if (!Singleton<InteractiveCommandController>.Instance.scenarioCancel)
			{
				yield return null;
				Vector3 vvv_ = Vector3.Lerp(before_, after_, startTime_);
				if (null != ClothControl_)
				{
					ClothControl_.Cloth_.externalAcceleration = new Vector3(vvv_.x, vvv_.y, vvv_.z);
				}
			}
		}

		public IEnumerator SetRandom(Vector3 before_, Vector3 after_, float startTime_)
		{
			if (!Singleton<InteractiveCommandController>.Instance.scenarioCancel)
			{
				yield return null;
				Vector3 vvv_ = Vector3.Lerp(before_, after_, startTime_);
				if (null != ClothControl_)
				{
					ClothControl_.Cloth_.randomAcceleration = new Vector3(vvv_.x, vvv_.y, vvv_.z);
				}
			}
		}

		public IEnumerator SetReset(float startTime_)
		{
			if (!Singleton<InteractiveCommandController>.Instance.scenarioCancel)
			{
				if (null != ClothControl_)
				{
					ClothControl_.Cloth_.enabled = false;
				}
				yield return new WaitForSeconds(startTime_);
				if (null != ClothControl_)
				{
					ClothControl_.Cloth_.enabled = true;
				}
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (_dic.ContainsKey("Cloth") && (bool)female && null != female.SkirtClothControl_)
			{
				ClothControl_ = female.SkirtClothControl_;
				if (null != ClothControl_)
				{
					if (_dic["Cloth"].Equals("true"))
					{
						ClothControl_.Cloth_.enabled = true;
						if (_dic.ContainsKey("External"))
						{
							string text = _dic["External"];
							string[] array = text.Split(',');
							beforeExternal_ = new Vector3(ClothControl_.Cloth_.externalAcceleration.x, ClothControl_.Cloth_.externalAcceleration.y, ClothControl_.Cloth_.externalAcceleration.z);
							InteractiveCommandHelper.Instance.StartCoroutine(SetExternal(beforeExternal_, new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2])), 1f));
						}
						if (_dic.ContainsKey("Random"))
						{
							string text2 = _dic["Random"];
							string[] array2 = text2.Split(',');
							beforeRandom_ = new Vector3(ClothControl_.Cloth_.randomAcceleration.x, ClothControl_.Cloth_.randomAcceleration.y, ClothControl_.Cloth_.randomAcceleration.z);
							InteractiveCommandHelper.Instance.StartCoroutine(SetRandom(beforeRandom_, new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2])), 1f));
						}
					}
					else
					{
						ClothControl_.Cloth_.enabled = false;
					}
				}
			}
			if (_dic.ContainsKey("Reset"))
			{
				InteractiveCommandHelper.Instance.StartCoroutine(SetReset(0.1f));
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			for (; i < _list.Count; i++)
			{
				Match match = Regex.Match(_list[i], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
