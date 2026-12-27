using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MovementEffects;
using UnityEngine;

public class test : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_RunFor10Seconds_003Ec__IteratorE5 : IDisposable, IEnumerator, IEnumerator<float>
	{
		internal int _0024PC;

		internal float _0024current;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
		{
			return _0024current;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				Debug.Log("Starting 10 second run.");
				_0024current = Timing.WaitForSeconds(10f);
				_0024PC = 1;
				return true;
			case 1u:
				Debug.Log("Finished 10 second run.");
				_0024PC = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_RunFor1Second_003Ec__IteratorE6 : IDisposable, IEnumerator, IEnumerator<float>
	{
		internal IEnumerator<float> waitHandle;

		internal int _0024PC;

		internal float _0024current;

		internal IEnumerator<float> _003C_0024_003EwaitHandle;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
		{
			return _0024current;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				Debug.Log("Yielding 1s..");
				_0024current = Timing.WaitUntilDone(waitHandle);
				_0024PC = 1;
				break;
			case 1u:
				Debug.Log("Starting 1 second run.");
				_0024current = Timing.WaitForSeconds(1f);
				_0024PC = 2;
				break;
			case 2u:
				Debug.Log("Finished 1 second run.");
				_0024PC = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_RunFor5Seconds_003Ec__IteratorE7 : IDisposable, IEnumerator, IEnumerator<float>
	{
		internal IEnumerator<float> waitHandle;

		internal int _0024PC;

		internal float _0024current;

		internal IEnumerator<float> _003C_0024_003EwaitHandle;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private float System_002ECollections_002EGeneric_002EIEnumerator_003Cfloat_003E_002Eget_Current()
		{
			return _0024current;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				Debug.Log("Yielding 5s..");
				_0024current = Timing.WaitUntilDone(waitHandle);
				_0024PC = 1;
				break;
			case 1u:
				Debug.Log("Starting 5 second run.");
				_0024current = Timing.WaitForSeconds(5f);
				_0024PC = 2;
				break;
			case 2u:
				Debug.Log("Finished 5 second run.");
				_0024PC = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private void Start()
	{
		IEnumerator<float> waitHandle = Timing.RunCoroutine(_RunFor10Seconds());
		waitHandle = Timing.RunCoroutine(_RunFor1Second(waitHandle));
		Timing.RunCoroutine(_RunFor5Seconds(waitHandle));
	}

	[DebuggerHidden]
	private IEnumerator<float> _RunFor10Seconds()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003C_RunFor10Seconds_003Ec__IteratorE5();
	}

	[DebuggerHidden]
	private IEnumerator<float> _RunFor1Second(IEnumerator<float> waitHandle)
	{
		//yield-return decompiler failed: Could not find currentField
		_003C_RunFor1Second_003Ec__IteratorE6 obj = new _003C_RunFor1Second_003Ec__IteratorE6();
		obj.waitHandle = waitHandle;
		obj._003C_0024_003EwaitHandle = waitHandle;
		return obj;
	}

	[DebuggerHidden]
	private IEnumerator<float> _RunFor5Seconds(IEnumerator<float> waitHandle)
	{
		//yield-return decompiler failed: Could not find currentField
		_003C_RunFor5Seconds_003Ec__IteratorE7 obj = new _003C_RunFor5Seconds_003Ec__IteratorE7();
		obj.waitHandle = waitHandle;
		obj._003C_0024_003EwaitHandle = waitHandle;
		return obj;
	}
}
