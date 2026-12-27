namespace ASA
{
	public class SingletonClass<T> where T : class, new()
	{
		private static T obj;

		public static T Instance
		{
			get
			{
				if (obj == null)
				{
					obj = new T();
				}
				return obj;
			}
		}

		private SingletonClass()
		{
		}
	}
}
