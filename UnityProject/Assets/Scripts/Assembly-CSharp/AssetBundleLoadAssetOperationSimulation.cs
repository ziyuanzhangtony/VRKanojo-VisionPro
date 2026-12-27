using UnityEngine;

public class AssetBundleLoadAssetOperationSimulation : AssetBundleLoadAssetOperation
{
	private Object[] m_SimulatedObjects;

	public AssetBundleLoadAssetOperationSimulation(Object simulatedObject)
	{
		m_SimulatedObjects = new Object[1] { simulatedObject };
	}

	public AssetBundleLoadAssetOperationSimulation(Object[] simulatedObjects)
	{
		m_SimulatedObjects = simulatedObjects;
	}

	public override bool IsEmpty()
	{
		return m_SimulatedObjects == null || m_SimulatedObjects.Length == 0 || m_SimulatedObjects[0] == null;
	}

	public override T GetAsset<T>()
	{
		return m_SimulatedObjects[0] as T;
	}

	public override T[] GetAllAssets<T>()
	{
		int num = 0;
		Object[] simulatedObjects = m_SimulatedObjects;
		foreach (Object obj in simulatedObjects)
		{
			if (obj is T)
			{
				num++;
			}
		}
		T[] array = new T[num];
		int num2 = 0;
		Object[] simulatedObjects2 = m_SimulatedObjects;
		foreach (Object obj2 in simulatedObjects2)
		{
			T val = obj2 as T;
			if (val != null)
			{
				array[num2++] = val;
			}
		}
		return array;
	}

	public override bool Update()
	{
		return false;
	}

	public override bool IsDone()
	{
		return true;
	}
}
