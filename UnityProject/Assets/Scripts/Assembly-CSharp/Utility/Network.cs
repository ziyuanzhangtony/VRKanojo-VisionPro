using System.Net.NetworkInformation;

namespace Utility
{
	public static class Network
	{
		public static string GetMACAddress()
		{
			string text = string.Empty;
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			if (allNetworkInterfaces != null)
			{
				NetworkInterface[] array = allNetworkInterfaces;
				foreach (NetworkInterface networkInterface in array)
				{
					PhysicalAddress physicalAddress = networkInterface.GetPhysicalAddress();
					if (physicalAddress != null && physicalAddress.GetAddressBytes().Length == 6)
					{
						string text2 = physicalAddress.ToString();
						text += text2;
						Debug.Log(text2);
					}
				}
			}
			return text;
		}
	}
}
