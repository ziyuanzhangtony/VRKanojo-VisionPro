using System;
using System.IO;

[Serializable]
public abstract class CharFileInfoStatus : BlockControlBase
{
	public int statusLoadVersion;

	public byte[] clothesState_;

	public bool[] showAccessory;

	public int eyesPtn;

	public float eyesOpen = 1f;

	public float eyesFixed = -1f;

	public int mouthPtn;

	public float mouthOpen;

	public float mouthFixed = -1f;

	public byte tongueState;

	public int eyesLookPtn;

	public int eyesTargetNo;

	public float eyesTargetRate = 1f;

	public int neckLookPtn;

	public int neckTargetNo;

	public float neckTargetRate = 1f;

	public bool eyesBlink = true;

	public bool disableShapeMouth;

	public CharFileInfoStatus()
		: base("ステータス情報", 3)
	{
		showAccessory = new bool[12];
	}

	protected void MemberInitialize()
	{
		for (int i = 0; i < clothesState_.Length; i++)
		{
			clothesState_[i] = 0;
		}
		for (int j = 0; j < showAccessory.Length; j++)
		{
			showAccessory[j] = true;
		}
	}

	public override byte[] SaveBytes()
	{
		Debug.Log("____SaveBytes___");
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write(12);
				for (int i = 0; i < showAccessory.Length; i++)
				{
					binaryWriter.Write(showAccessory[i]);
				}
				binaryWriter.Write(eyesPtn);
				binaryWriter.Write(eyesOpen);
				binaryWriter.Write(eyesFixed);
				binaryWriter.Write(mouthPtn);
				binaryWriter.Write(mouthOpen);
				binaryWriter.Write(mouthFixed);
				binaryWriter.Write(tongueState);
				binaryWriter.Write(eyesLookPtn);
				binaryWriter.Write(eyesTargetNo);
				binaryWriter.Write(eyesTargetRate);
				binaryWriter.Write(neckLookPtn);
				binaryWriter.Write(neckTargetNo);
				binaryWriter.Write(neckTargetRate);
				binaryWriter.Write(eyesBlink);
				binaryWriter.Write(disableShapeMouth);
				SaveSub(binaryWriter);
				return memoryStream.ToArray();
			}
		}
	}

	public override bool LoadBytes(byte[] data, int statusVer)
	{
		Debug.Log("____LoadBytes___");
		using (MemoryStream input = new MemoryStream(data))
		{
			using (BinaryReader binaryReader = new BinaryReader(input))
			{
				int num = binaryReader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					showAccessory[i] = binaryReader.ReadBoolean();
				}
				eyesPtn = binaryReader.ReadInt32();
				eyesOpen = binaryReader.ReadSingle();
				eyesFixed = binaryReader.ReadSingle();
				mouthPtn = binaryReader.ReadInt32();
				mouthOpen = binaryReader.ReadSingle();
				mouthFixed = binaryReader.ReadSingle();
				tongueState = binaryReader.ReadByte();
				eyesLookPtn = binaryReader.ReadInt32();
				eyesTargetNo = binaryReader.ReadInt32();
				eyesTargetRate = binaryReader.ReadSingle();
				neckLookPtn = binaryReader.ReadInt32();
				neckTargetNo = binaryReader.ReadInt32();
				neckTargetRate = binaryReader.ReadSingle();
				eyesBlink = binaryReader.ReadBoolean();
				if (2 <= statusVer)
				{
					disableShapeMouth = binaryReader.ReadBoolean();
				}
				return LoadSub(binaryReader, statusVer);
			}
		}
	}

	protected abstract bool SaveSub(BinaryWriter bw);

	protected abstract bool LoadSub(BinaryReader br, int statusVer);
}
