using System;
using UnityEngine;

namespace Manager
{
	public sealed class Key : Singleton<Key>
	{
		public enum Config
		{
			IconDel = 0,
			Pause = 1
		}

		public enum Drag
		{
			No = 0,
			In = 1,
			On = 2,
			Out = 3
		}

		public enum Button
		{
			Left = 0,
			Right = 1,
			Center = 2
		}

		public delegate bool DragFunc(Button button);

		private Drag[] dragButtons = new Drag[Enum.GetNames(typeof(Button)).Length];

		private readonly bool[] Keys = new bool[Enum.GetNames(typeof(Config)).Length];

		public Drag LeftDrag
		{
			get
			{
				return dragButtons[0];
			}
		}

		public Drag RightDrag
		{
			get
			{
				return dragButtons[1];
			}
		}

		public Drag CenterDrag
		{
			get
			{
				return dragButtons[2];
			}
		}

		public float MouseMoveX
		{
			get
			{
				return Mathf.Abs(Input.GetAxis("Mouse X") * Time.unscaledDeltaTime);
			}
		}

		public float MouseMoveY
		{
			get
			{
				return Mathf.Abs(Input.GetAxis("Mouse Y") * Time.unscaledDeltaTime);
			}
		}

		public float MouseMove
		{
			get
			{
				return MouseMoveX + MouseMoveY;
			}
		}

		public event DragFunc DragInCheckEvent;

		public event DragFunc DragOutCheckEvent;

		public bool KeyCheck(Config config)
		{
			return Keys[(int)config];
		}

		protected override void Awake()
		{
			if (CheckInstance())
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				Keys[0] = false;
				Keys[1] = false;
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
			if (Singleton<Scene>.IsInstance() && Singleton<Scene>.Instance.IsNowLoadingFade)
			{
				return;
			}
			for (int i = 0; i < dragButtons.Length; i++)
			{
				if (dragButtons[i] == Drag.No)
				{
					bool flag = true;
					if (!DragInCheckEvent.IsNullOrEmpty())
					{
						flag = DragInCheckEvent((Button)i);
					}
					if (flag && Input.GetMouseButtonDown(i))
					{
						dragButtons[i] = Drag.In;
					}
				}
				else if (dragButtons[i] == Drag.In)
				{
					dragButtons[i] = (Input.GetMouseButton(i) ? Drag.On : Drag.No);
				}
				else if (dragButtons[i] == Drag.On)
				{
					if (Input.GetMouseButtonUp(i))
					{
						bool flag2 = true;
						if (!DragOutCheckEvent.IsNullOrEmpty())
						{
							flag2 = DragOutCheckEvent((Button)i);
						}
						dragButtons[i] = (flag2 ? Drag.Out : Drag.No);
					}
					else if (!Input.GetMouseButton(i))
					{
						dragButtons[i] = Drag.No;
					}
				}
				else if (dragButtons[i] == Drag.Out && !Input.GetMouseButton(i))
				{
					dragButtons[i] = Drag.No;
				}
			}
			if (Input.GetKeyDown(KeyCode.Delete))
			{
				Keys[0] = !Keys[0];
			}
		}
	}
}
