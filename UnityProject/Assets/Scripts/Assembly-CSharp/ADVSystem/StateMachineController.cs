using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace ADVSystem
{
	public class StateMachineController : MonoBehaviour
	{
		public enum Kind
		{
			StateEnter = 0,
			StateExit = 1,
			StateMachineEnter = 2,
			StateMachineExit = 3
		}

		private class FuncInfo
		{
			public bool isOnce = true;

			public UnityAction func;
		}

		private Dictionary<string, Dictionary<Kind, List<FuncInfo>>> dicFunc = new Dictionary<string, Dictionary<Kind, List<FuncInfo>>>();

		public bool AddFunc(string _name, Kind _kind, UnityAction _func, bool _isOnce = true)
		{
			if (_func == null)
			{
				return false;
			}
			Dictionary<Kind, List<FuncInfo>> value = null;
			if (!dicFunc.TryGetValue(_name, out value))
			{
				return false;
			}
			List<FuncInfo> value2 = null;
			if (!value.TryGetValue(_kind, out value2))
			{
				value.Add(_kind, new List<FuncInfo>());
				value2 = value[_kind];
			}
			value2.Add(new FuncInfo
			{
				isOnce = _isOnce,
				func = _func
			});
			return true;
		}

		public void Func(string _name, Kind _kind)
		{
			Dictionary<Kind, List<FuncInfo>> value = null;
			if (!dicFunc.TryGetValue(_name, out value))
			{
				return;
			}
			List<FuncInfo> value2 = null;
			if (value.TryGetValue(_kind, out value2) && !value2.IsNullOrEmpty())
			{
				for (int i = 0; i < value2.Count; i++)
				{
					value2[i].func();
				}
				value[_kind] = value2.Where((FuncInfo v) => !v.isOnce).ToList();
			}
		}

		private void Start()
		{
			Animator component = GetComponent<Animator>();
			if (component == null)
			{
				Object.Destroy(this);
			}
			StateMachine[] behaviours = component.GetBehaviours<StateMachine>();
			if (behaviours.IsNullOrEmpty())
			{
				return;
			}
			StateMachine[] array = behaviours;
			foreach (StateMachine stateMachine in array)
			{
				stateMachine.StateMachineController = this;
				if (!dicFunc.ContainsKey(stateMachine.Name))
				{
					dicFunc.Add(stateMachine.Name, new Dictionary<Kind, List<FuncInfo>>());
				}
			}
		}

		private void OnDestroy()
		{
			Animator component = GetComponent<Animator>();
			if (component == null)
			{
				Object.Destroy(this);
			}
			StateMachine[] behaviours = component.GetBehaviours<StateMachine>();
			if (!behaviours.IsNullOrEmpty())
			{
				StateMachine[] array = behaviours;
				foreach (StateMachine stateMachine in array)
				{
					stateMachine.StateMachineController = null;
				}
			}
		}
	}
}
