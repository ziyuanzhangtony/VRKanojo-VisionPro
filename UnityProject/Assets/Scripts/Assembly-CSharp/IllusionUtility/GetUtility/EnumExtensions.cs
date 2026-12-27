using System;

namespace IllusionUtility.GetUtility
{
	public static class EnumExtensions
	{
		public static bool HasFlag(this Enum self, Enum flag)
		{
			return self.AND(flag) == Convert.ToUInt64(flag);
		}

		public static ulong Add(this Enum self, Enum flag)
		{
			return self.OR(flag);
		}

		public static ulong Sub(this Enum self, Enum flag)
		{
			return Convert.ToUInt64(self) & flag.NOT();
		}

		public static ulong Get(this Enum self, Enum flag)
		{
			return self.AND(flag);
		}

		public static ulong Reverse(this Enum self, Enum flag)
		{
			return self.XOR(flag);
		}

		public static ulong NOT(this Enum self)
		{
			return ~Convert.ToUInt64(self);
		}

		public static ulong AND(this Enum self, Enum flag)
		{
			return Convert.ToUInt64(self) & Convert.ToUInt64(flag);
		}

		public static ulong OR(this Enum self, Enum flag)
		{
			return Convert.ToUInt64(self) | Convert.ToUInt64(flag);
		}

		public static ulong XOR(this Enum self, Enum flag)
		{
			return Convert.ToUInt64(self) ^ Convert.ToUInt64(flag);
		}
	}
}
