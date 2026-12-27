using Manager;
using UnityEngine;

namespace Config
{
	public class LightSystem : BaseSystem
	{
		public bool rimLight;

		public int skinLightPower = 50;

		public int skinShadowType;

		public LightSystem(string elementName)
			: base(elementName)
		{
		}

		public void SetRimLight(bool _flag)
		{
			rimLight = _flag;
		}

		public void SetSkinShadow(int skinShadowType_)
		{
			if (Singleton<Scene>.IsInstance())
			{
				skinShadowType = skinShadowType_;
				switch (skinShadowType_)
				{
				case 0:
					Singleton<Scene>.Instance.VRKanojoCommandControl_.lightObj_.enabled = false;
					Singleton<Scene>.Instance.VRKanojoCommandControl_.lightObj_.transform.localRotation = Quaternion.identity;
					Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_cameraLightFront_.shadows = LightShadows.None;
					break;
				case 1:
					Singleton<Scene>.Instance.VRKanojoCommandControl_.lightObj_.enabled = true;
					Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_cameraLightFront_.shadows = LightShadows.Hard;
					break;
				case 2:
					Singleton<Scene>.Instance.VRKanojoCommandControl_.lightObj_.enabled = false;
					Singleton<Scene>.Instance.VRKanojoCommandControl_.lightObj_.transform.localRotation = Quaternion.identity;
					Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_cameraLightFront_.shadows = LightShadows.Hard;
					break;
				}
			}
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			rimLight = false;
			skinLightPower = 50;
			skinShadowType = 0;
		}
	}
}
