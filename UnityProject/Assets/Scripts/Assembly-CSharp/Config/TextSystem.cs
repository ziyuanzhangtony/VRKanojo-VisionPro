using UnityEngine;

namespace Config
{
	public class TextSystem : BaseSystem
	{
		public bool TextFlag;

		public Color WindowColor = Color.white;

		public TextSystem(string elementName)
			: base(elementName)
		{
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			TextFlag = true;
			WindowColor = Color.white;
		}
	}
}
