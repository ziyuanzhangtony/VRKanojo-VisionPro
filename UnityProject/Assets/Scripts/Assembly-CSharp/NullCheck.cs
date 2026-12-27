using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

public static class NullCheck
{
	public static bool IsNullOrEmpty(this string self)
	{
		return string.IsNullOrEmpty(self);
	}

	public static bool IsNullOrWhiteSpace(this string self)
	{
		return self == null || self.Trim() == string.Empty;
	}

	public static bool IsNullOrEmpty<T>(this IList<T> self)
	{
		return self == null || self.Count == 0;
	}

	public static bool IsNullOrEmpty<T>(this List<T> self)
	{
		return self == null || self.Count == 0;
	}

	public static bool IsNullOrEmpty(this MulticastDelegate self)
	{
		if ((object)self == null || self.GetInvocationList() == null)
		{
			return true;
		}
		return self.GetInvocationList().Length == 0;
	}

	public static T[] Empty<T>()
	{
		return (T[])Enumerable.Empty<T>();
	}

	public static T SafeGet<T>(this T[] array, int index)
	{
		if ((uint)index < array.Length)
		{
			return array[index];
		}
		return default(T);
	}

	public static T SafeGet<T>(this List<T> list, int index)
	{
		if ((uint)index < list.Count)
		{
			return list[index];
		}
		return default(T);
	}

	public static void Call(this Action action)
	{
		if (action != null)
		{
			action();
		}
	}

	public static void Call<T>(this Action<T> action, T arg)
	{
		if (action != null)
		{
			action(arg);
		}
	}

	public static void Call<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
	{
		if (action != null)
		{
			action(arg1, arg2);
		}
	}

	public static void Call<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
	{
		if (action != null)
		{
			action(arg1, arg2, arg3);
		}
	}

	public static TResult Call<TResult>(this Func<TResult> func, [Optional] TResult result)
	{
		return (func == null) ? result : func();
	}

	public static TResult Call<T, TResult>(this Func<T, TResult> func, T arg, [Optional] TResult result)
	{
		return (func == null) ? result : func(arg);
	}

	public static TResult Call<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2, [Optional] TResult result)
	{
		return (func == null) ? result : func(arg1, arg2);
	}

	public static TResult Call<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3, [Optional] TResult result)
	{
		return (func == null) ? result : func(arg1, arg2, arg3);
	}
}
