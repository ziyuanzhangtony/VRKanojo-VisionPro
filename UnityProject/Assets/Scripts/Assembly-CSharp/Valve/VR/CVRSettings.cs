using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Valve.VR
{
	public class CXRSettings
	{
		private IXRSettings FnTable;

		internal CXRSettings(IntPtr pInterface)
		{
			FnTable = (IXRSettings)Marshal.PtrToStructure(pInterface, typeof(IXRSettings));
		}

		public string GetSettingsErrorNameFromEnum(EXRSettingsError eError)
		{
			IntPtr ptr = FnTable.GetSettingsErrorNameFromEnum(eError);
			return Marshal.PtrToStringAnsi(ptr);
		}

		public bool Sync(bool bForce, ref EXRSettingsError peError)
		{
			return FnTable.Sync(bForce, ref peError);
		}

		public void SetBool(string pchSection, string pchSettingsKey, bool bValue, ref EXRSettingsError peError)
		{
			FnTable.SetBool(pchSection, pchSettingsKey, bValue, ref peError);
		}

		public void SetInt32(string pchSection, string pchSettingsKey, int nValue, ref EXRSettingsError peError)
		{
			FnTable.SetInt32(pchSection, pchSettingsKey, nValue, ref peError);
		}

		public void SetFloat(string pchSection, string pchSettingsKey, float flValue, ref EXRSettingsError peError)
		{
			FnTable.SetFloat(pchSection, pchSettingsKey, flValue, ref peError);
		}

		public void SetString(string pchSection, string pchSettingsKey, string pchValue, ref EXRSettingsError peError)
		{
			FnTable.SetString(pchSection, pchSettingsKey, pchValue, ref peError);
		}

		public bool GetBool(string pchSection, string pchSettingsKey, ref EXRSettingsError peError)
		{
			return FnTable.GetBool(pchSection, pchSettingsKey, ref peError);
		}

		public int GetInt32(string pchSection, string pchSettingsKey, ref EXRSettingsError peError)
		{
			return FnTable.GetInt32(pchSection, pchSettingsKey, ref peError);
		}

		public float GetFloat(string pchSection, string pchSettingsKey, ref EXRSettingsError peError)
		{
			return FnTable.GetFloat(pchSection, pchSettingsKey, ref peError);
		}

		public void GetString(string pchSection, string pchSettingsKey, StringBuilder pchValue, uint unValueLen, ref EXRSettingsError peError)
		{
			FnTable.GetString(pchSection, pchSettingsKey, pchValue, unValueLen, ref peError);
		}

		public void RemoveSection(string pchSection, ref EXRSettingsError peError)
		{
			FnTable.RemoveSection(pchSection, ref peError);
		}

		public void RemoveKeyInSection(string pchSection, string pchSettingsKey, ref EXRSettingsError peError)
		{
			FnTable.RemoveKeyInSection(pchSection, pchSettingsKey, ref peError);
		}
	}
}
