namespace Config
{
	public class LanguageSystem : BaseSystem
	{
		public int language = 10;

		public int custom;

		public LanguageSystem(string elementName)
			: base(elementName)
		{
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			language = 10;
		}
	}
}
