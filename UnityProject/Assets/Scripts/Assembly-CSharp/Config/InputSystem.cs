namespace Config
{
	public class InputSystem : BaseSystem
	{
		public byte controlType = 1;

		public byte recenterType;

		public byte hInteracticeType = 1;

		public float cameraMoveAmount = 1f;

		public byte CameraRigMoveType_;

		public byte UseXInputControl;

		public InputSystem(string elementName)
			: base(elementName)
		{
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			controlType = 1;
			recenterType = 0;
			hInteracticeType = 1;
			cameraMoveAmount = 1f;
			CameraRigMoveType_ = 0;
			UseXInputControl = 0;
		}
	}
}
