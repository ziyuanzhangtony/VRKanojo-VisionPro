using System;
using System.Reflection;
using System.Xml;
using Manager;

namespace Config
{
	public class SoundSystem : BaseSystem
	{
		public SoundData Master = new SoundData();

		public SoundData BGM = new SoundData();

		public SoundData ENV = new SoundData();

		public SoundData SystemSE = new SoundData();

		public SoundData GameSE = new SoundData();

		public SoundData[] Sounds
		{
			get
			{
				return new SoundData[5] { Master, BGM, ENV, SystemSE, GameSE };
			}
		}

		public SoundSystem(string elementName)
			: base(elementName)
		{
			Master.ChangeEvent += (SoundData sd) =>
			{
				MixerVolume.Set(Manager.Sound.Mixer_, MixerVolume.Names.MasterVolume, sd.GetVolume());
			};
			BGM.ChangeEvent += (SoundData sd) =>
			{
				MixerVolume.Set(Manager.Sound.Mixer_, MixerVolume.Names.BGMVolume, sd.GetVolume());
			};
			ENV.ChangeEvent += (SoundData sd) =>
			{
				MixerVolume.Set(Manager.Sound.Mixer_, MixerVolume.Names.ENVVolume, sd.GetVolume());
			};
			SystemSE.ChangeEvent += (SoundData sd) =>
			{
				MixerVolume.Set(Manager.Sound.Mixer_, MixerVolume.Names.SystemSEVolume, sd.GetVolume());
			};
			GameSE.ChangeEvent += (SoundData sd) =>
			{
				MixerVolume.Set(Manager.Sound.Mixer_, MixerVolume.Names.GameSEVolume, sd.GetVolume());
			};
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			SoundData[] sounds = Sounds;
			foreach (SoundData soundData in sounds)
			{
				soundData.Switch = true;
			}
			Master.Volume = 100;
			BGM.Volume = 40;
			ENV.Volume = 80;
			SystemSE.Volume = 50;
			GameSE.Volume = 70;
		}

		public override void Read(string rootName, XmlDocument xml)
		{
			try
			{
				XmlNodeList xmlNodeList = null;
				FieldInfo[] fieldInfos = base.FieldInfos;
				for (int i = 0; i < fieldInfos.Length; i++)
				{
					string xpath = rootName + "/" + elementName + "/" + fieldInfos[i].Name;
					xmlNodeList = xml.SelectNodes(xpath);
					if (xmlNodeList != null)
					{
						XmlElement xmlElement = xmlNodeList.Item(0) as XmlElement;
						if (xmlElement != null)
						{
							Sounds[i].Parse(xmlElement.InnerText);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
			}
		}

		public override void Write(XmlWriter writer)
		{
			FieldInfo[] fieldInfos = base.FieldInfos;
			writer.WriteStartElement(elementName);
			for (int i = 0; i < fieldInfos.Length; i++)
			{
				writer.WriteStartElement(fieldInfos[i].Name);
				writer.WriteValue(Sounds[i]);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}
	}
}
