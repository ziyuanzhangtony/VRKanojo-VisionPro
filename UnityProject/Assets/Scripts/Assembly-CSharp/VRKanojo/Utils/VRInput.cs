using System;
using Manager;
using UnityEngine;

namespace VRKanojo.Utils
{
	public class VRInput : MonoBehaviour
	{
		public enum SwipeDirection
		{
			NONE = 0,
			UP = 1,
			DOWN = 2,
			LEFT = 3,
			RIGHT = 4
		}

		[SerializeField]
		private float m_DoubleClickTime = 0.3f;

		[SerializeField]
		private float m_SwipeWidth = 0.3f;

		private Vector2 m_MouseDownPosition;

		private Vector2 m_MouseUpPosition;

		private float m_LastMouseUpTime;

		private float m_LastHorizontalValue;

		private float m_LastVerticalValue;

		public float DoubleClickTime
		{
			get
			{
				return m_DoubleClickTime;
			}
			set
			{
				m_DoubleClickTime = value;
			}
		}

		public event Action<SwipeDirection> OnSwipe;

		public event Action OnClick;

		public event Action OnDown;

		public event Action OnUp;

		public event Action OnDoubleClick;

		public event Action OnCancel;

		private void Update()
		{
			CheckInput();
		}

		private void CheckInput()
		{
			SwipeDirection swipeDirection = SwipeDirection.NONE;
			if (Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || VK_Input.DecisionDown)
			{
				m_MouseDownPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
				if (OnDown != null)
				{
					OnDown();
				}
			}
			if (Input.GetButtonUp("Fire1") || Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter))
			{
				m_MouseUpPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
				swipeDirection = DetectSwipe();
			}
			if (swipeDirection == SwipeDirection.NONE)
			{
				swipeDirection = DetectKeyboardEmulatedSwipe();
			}
			if (OnSwipe != null)
			{
				OnSwipe(swipeDirection);
			}
			if (Input.GetButtonUp("Fire1") || Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter) || VK_Input.DecisionUp)
			{
				if (OnUp != null)
				{
					OnUp();
				}
				if (Time.time - m_LastMouseUpTime < m_DoubleClickTime)
				{
					if (OnDoubleClick != null)
					{
						OnDoubleClick();
					}
				}
				else if (OnClick != null)
				{
					OnClick();
				}
				m_LastMouseUpTime = Time.time;
			}
			if (Input.GetButtonDown("Cancel") && OnCancel != null)
			{
				OnCancel();
			}
		}

		private SwipeDirection DetectSwipe()
		{
			Vector2 normalized = (m_MouseUpPosition - m_MouseDownPosition).normalized;
			bool flag = Mathf.Abs(normalized.x) < m_SwipeWidth;
			bool flag2 = Mathf.Abs(normalized.y) < m_SwipeWidth;
			if (normalized.y > 0f && flag)
			{
				return SwipeDirection.UP;
			}
			if (normalized.y < 0f && flag)
			{
				return SwipeDirection.DOWN;
			}
			if (normalized.x > 0f && flag2)
			{
				return SwipeDirection.RIGHT;
			}
			if (normalized.x < 0f && flag2)
			{
				return SwipeDirection.LEFT;
			}
			return SwipeDirection.NONE;
		}

		private SwipeDirection DetectKeyboardEmulatedSwipe()
		{
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			bool flag = Mathf.Abs(m_LastHorizontalValue) < float.Epsilon;
			bool flag2 = Mathf.Abs(m_LastVerticalValue) < float.Epsilon;
			m_LastHorizontalValue = axis;
			m_LastVerticalValue = axis2;
			if (axis2 > 0f && flag2)
			{
				return SwipeDirection.UP;
			}
			if (axis2 < 0f && flag2)
			{
				return SwipeDirection.DOWN;
			}
			if (axis > 0f && flag)
			{
				return SwipeDirection.RIGHT;
			}
			if (axis < 0f && flag)
			{
				return SwipeDirection.LEFT;
			}
			return SwipeDirection.NONE;
		}

		private void OnDestroy()
		{
			OnSwipe = null;
			OnClick = null;
			OnDoubleClick = null;
			OnDown = null;
			OnUp = null;
		}
	}
}
