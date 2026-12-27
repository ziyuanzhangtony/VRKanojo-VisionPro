using UnityEngine;

public static class Debug
{
	public static void Break()
	{
		if (IsEnable())
		{
			UnityEngine.Debug.Break();
		}
	}

	public static void Log(object message)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.Log(message);
		}
	}

	public static void Log(object message, Object context)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.Log(message, context);
		}
	}

	public static void LogWarning(object message)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.LogWarning(message);
		}
	}

	public static void LogWarning(object message, Object context)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.LogWarning(message, context);
		}
	}

	public static void LogError(object message)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.LogError(message);
		}
	}

	public static void LogError(object message, Object context)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.LogError(message, context);
		}
	}

	public static void Assert(bool condition)
	{
		if (!IsEnable())
		{
		}
	}

	public static void Assert(bool condition, object message)
	{
		if (!IsEnable())
		{
		}
	}

	public static void Assert(bool condition, object message, Object context)
	{
		if (!IsEnable())
		{
		}
	}

	public static void DrawLine(Vector3 start, Vector3 end, Color color)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.DrawLine(start, end, color);
		}
	}

	public static void DrawRay(Vector3 start, Vector3 dir, Color color)
	{
		if (IsEnable())
		{
			UnityEngine.Debug.DrawRay(start, dir, color);
		}
	}

	private static bool IsEnable()
	{
		return UnityEngine.Debug.isDebugBuild;
	}
}
