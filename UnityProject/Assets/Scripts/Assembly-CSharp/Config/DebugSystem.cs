namespace Config
{
	public class DebugSystem : BaseSystem
	{
		public bool FPSFlag;

		public bool ThrowFlag_ = true;

		public float ThrowTime_ = 1f;

		public bool CameraParseFlag;

		public int CameraParse = 96;

		public bool CameraScaleFlag;

		public float CameraScale = 1f;

		public DebugSystem(string elementName)
			: base(elementName)
		{
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			FPSFlag = false;
			ThrowFlag_ = true;
			ThrowTime_ = 1f;
			CameraParseFlag = false;
			CameraParse = 96;
			CameraScaleFlag = false;
			CameraScale = 1f;
		}
	}
}
