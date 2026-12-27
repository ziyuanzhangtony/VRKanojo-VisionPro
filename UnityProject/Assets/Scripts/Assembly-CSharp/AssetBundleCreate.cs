using UnityEngine;

public class AssetBundleCreate
{
	public AssetBundleCreateRequest m_CreateRequest;

	public int m_ReferencedCount;

	public AssetBundleCreate(AssetBundleCreateRequest request)
	{
		m_CreateRequest = request;
		m_ReferencedCount = 1;
	}
}
