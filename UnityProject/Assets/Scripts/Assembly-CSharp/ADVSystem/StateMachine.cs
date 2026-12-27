using UnityEngine;

namespace ADVSystem
{
	public class StateMachine : StateMachineBehaviour
	{
		[SerializeField]
		private new string name = string.Empty;

		public StateMachineController StateMachineController { get; set; }

		public string Name
		{
			get
			{
				return name;
			}
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateEnter(animator, stateInfo, layerIndex);
			if ((bool)StateMachineController)
			{
				StateMachineController.Func(name, StateMachineController.Kind.StateEnter);
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateExit(animator, stateInfo, layerIndex);
			if ((bool)StateMachineController)
			{
				StateMachineController.Func(name, StateMachineController.Kind.StateExit);
			}
		}

		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
			base.OnStateMachineEnter(animator, stateMachinePathHash);
			if ((bool)StateMachineController)
			{
				StateMachineController.Func(name, StateMachineController.Kind.StateMachineEnter);
			}
		}

		public override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
		{
			base.OnStateMachineExit(animator, stateMachinePathHash);
			if ((bool)StateMachineController)
			{
				StateMachineController.Func(name, StateMachineController.Kind.StateMachineExit);
			}
		}
	}
}
