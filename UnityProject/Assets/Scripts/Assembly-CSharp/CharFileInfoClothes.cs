using System;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine;

[Serializable]
public abstract class CharFileInfoClothes
{
	[Serializable]
	public class Accessory : ISerializable
	{
		public int type = -1;

		public int id = -1;

		public string parentKey = string.Empty;

		public Vector3 addPos = Vector3.zero;

		public Vector3 addRot = Vector3.zero;

		public Vector3 addScl = Vector3.one;

		public Accessory()
		{
		}

		protected Accessory(SerializationInfo info, StreamingContext context)
		{
			type = info.GetInt32("type");
			id = info.GetInt32("id");
			parentKey = info.GetString("parentKey");
			addPos.x = info.GetSingle("addPosX");
			addPos.y = info.GetSingle("addPosY");
			addPos.z = info.GetSingle("addPosZ");
			addRot.x = info.GetSingle("addRotX");
			addRot.y = info.GetSingle("addRotY");
			addRot.z = info.GetSingle("addRotZ");
			addScl.x = info.GetSingle("addSclX");
			addScl.y = info.GetSingle("addSclY");
			addScl.z = info.GetSingle("addSclZ");
		}

		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("type", type);
			info.AddValue("id", id);
			info.AddValue("parentKey", parentKey);
			info.AddValue("addPosX", addPos.x);
			info.AddValue("addPosY", addPos.y);
			info.AddValue("addPosZ", addPos.z);
			info.AddValue("addRotX", addRot.x);
			info.AddValue("addRotY", addRot.y);
			info.AddValue("addRotZ", addRot.z);
			info.AddValue("addSclX", addScl.x);
			info.AddValue("addSclY", addScl.y);
			info.AddValue("addSclZ", addScl.z);
		}

		public void MemberInitialize()
		{
			type = -1;
			id = -1;
			parentKey = string.Empty;
			addPos = Vector3.zero;
			addRot = Vector3.zero;
			addScl = Vector3.one;
		}

		public void Copy(Accessory src)
		{
			type = src.type;
			id = src.id;
			parentKey = src.parentKey;
			addPos = src.addPos;
			addRot = src.addRot;
			addScl = src.addScl;
		}

		public void Save(BinaryWriter writer)
		{
			writer.Write(type);
			writer.Write(id);
			writer.Write(parentKey);
			writer.Write(addPos.x);
			writer.Write(addPos.y);
			writer.Write(addPos.z);
			writer.Write(addRot.x);
			writer.Write(addRot.y);
			writer.Write(addRot.z);
			writer.Write(addScl.x);
			writer.Write(addScl.y);
			writer.Write(addScl.z);
		}

		public void Load(BinaryReader reader, int verClothes, int verColor)
		{
			type = reader.ReadInt32();
			id = reader.ReadInt32();
			parentKey = reader.ReadString();
			addPos.x = reader.ReadSingle();
			addPos.y = reader.ReadSingle();
			addPos.z = reader.ReadSingle();
			addRot.x = reader.ReadSingle();
			addRot.y = reader.ReadSingle();
			addRot.z = reader.ReadSingle();
			addScl.x = reader.ReadSingle();
			addScl.y = reader.ReadSingle();
			addScl.z = reader.ReadSingle();
		}
	}

	public const int ClothesFileVersion = 2;

	public readonly int clothesKindNum;

	public int[] clothesId;

	public byte clothesTypeSex;

	private Accessory[] _accessory;

	public Accessory[] accessory
	{
		get
		{
			return _accessory;
		}
		private set
		{
			_accessory = value;
		}
	}

	public CharFileInfoClothes(string fileMarkName, string fileDirectory, int cknum)
	{
		clothesKindNum = cknum;
		clothesId = new int[clothesKindNum];
		accessory = new Accessory[12];
		for (int i = 0; i < accessory.Length; i++)
		{
			accessory[i] = new Accessory();
		}
	}

	protected void MemberInitialize()
	{
	}

	public abstract bool Copy(CharFileInfoClothes srcData);

	protected abstract bool SaveSub(BinaryWriter bw);

	protected abstract bool LoadSub(BinaryReader br, int clothesVer, int colorVer);
}
