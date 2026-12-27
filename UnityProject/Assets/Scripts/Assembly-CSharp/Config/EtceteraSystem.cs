using System;
using Manager;
using UnityEngine.SceneManagement;

namespace Config
{
	public class EtceteraSystem : BaseSystem
	{
		public byte FemaleView;

		public byte[] FemaleClothesState = new byte[Enum.GetNames(typeof(CharDefine.ClothesStateKindFemale)).Length];

		public byte[] FemaleAccessoryState = new byte[Enum.GetNames(typeof(CharaListInfo.TypeAccessoryFbx)).Length];

		public byte MaleType = 1;

		public bool IsSon = true;

		public bool IsMaleClothes = true;

		public int SemenType = 1;

		public bool IsGomu = true;

		public bool MainGuide = true;

		public bool InteractiveGuide = true;

		public bool HGuide = true;

		public bool DressBoxGuide = true;

		public bool NightRoom;

		public EtceteraSystem(string elementName)
			: base(elementName)
		{
		}

		public override void Init()
		{
			for (int i = 0; i < 6; i++)
			{
				SetDefault(i);
			}
		}

		public void SetDefault(int type_)
		{
			switch (type_)
			{
			case 0:
				break;
			case 1:
				FemaleView = 0;
				break;
			case 2:
			{
				for (int j = 0; j < FemaleClothesState.Length; j++)
				{
					FemaleClothesState[j] = 3;
				}
				break;
			}
			case 3:
			{
				for (int i = 0; i < FemaleAccessoryState.Length; i++)
				{
					FemaleAccessoryState[i] = 2;
				}
				break;
			}
			case 4:
				MaleType = 1;
				IsSon = true;
				IsMaleClothes = true;
				SemenType = 1;
				IsGomu = true;
				break;
			case 5:
				MainGuide = true;
				InteractiveGuide = true;
				HGuide = true;
				DressBoxGuide = true;
				break;
			case 6:
				NightRoom = false;
				break;
			}
		}

		public void SetALLClothAuto(CharFemale chaFemale)
		{
			for (int i = 0; i < chaFemale.statusInfo.clothesState_.Length; i++)
			{
				if (FemaleClothesState[i] != 3)
				{
					chaFemale.statusInfo.clothesState_[i] = FemaleClothesState[i];
				}
			}
		}

		public void ALLClothChange(CharFemale chaFemale)
		{
			for (int i = 0; i < chaFemale.statusInfo.clothesState_.Length; i++)
			{
				if (FemaleClothesState[i] == 3)
				{
					switch (SceneManager.GetActiveScene().name)
					{
					case "VK_Adv":
						chaFemale.statusInfo.clothesState_[i] = 0;
						break;
					case "VR_Houshi":
						chaFemale.statusInfo.clothesState_[i] = 2;
						break;
					case "VR_Sonyu":
						chaFemale.statusInfo.clothesState_[i] = 2;
						break;
					case "aibu":
						chaFemale.statusInfo.clothesState_[i] = 2;
						break;
					case "kiss":
						chaFemale.statusInfo.clothesState_[i] = 0;
						break;
					default:
						chaFemale.statusInfo.clothesState_[i] = 0;
						break;
					}
					if (Singleton<Map>.Instance.objMap != null && (Singleton<Map>.Instance.MapNo == 3 || Singleton<Map>.Instance.objMap.name.Equals("Map02")))
					{
						chaFemale.statusInfo.clothesState_[i] = 2;
					}
				}
				else
				{
					chaFemale.statusInfo.clothesState_[i] = FemaleClothesState[i];
				}
			}
		}

		public void ALLAccessoryChange(CharFemale chaFemale)
		{
			for (int i = 0; i < chaFemale.statusInfo.showAccessory.Length; i++)
			{
				if (FemaleAccessoryState[i] == 2)
				{
					switch (SceneManager.GetActiveScene().name)
					{
					case "VK_Adv":
						chaFemale.statusInfo.showAccessory[i] = true;
						break;
					case "VR_Houshi":
						chaFemale.statusInfo.showAccessory[i] = false;
						break;
					case "VR_Sonyu":
						chaFemale.statusInfo.showAccessory[i] = false;
						break;
					case "aibu":
						chaFemale.statusInfo.showAccessory[i] = false;
						break;
					case "kiss":
						chaFemale.statusInfo.showAccessory[i] = true;
						break;
					default:
						chaFemale.statusInfo.showAccessory[i] = true;
						break;
					}
				}
				else
				{
					chaFemale.statusInfo.showAccessory[i] = FemaleAccessoryState[i] == 0;
				}
			}
		}
	}
}
