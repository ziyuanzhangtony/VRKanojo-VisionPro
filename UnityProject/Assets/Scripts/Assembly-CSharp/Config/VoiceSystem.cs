using System;
using System.Collections.Generic;
using System.Xml;
using Manager;

namespace Config
{
	public class VoiceSystem : BaseSystem
	{
		public class Voice
		{
			public string file { get; private set; }

			public SoundData sound { get; private set; }

			public Voice(string file, SoundData sound)
			{
				this.file = file;
				this.sound = sound;
			}
		}

		public SoundData PCM = new SoundData();

		public VoiceSystem(string elementName, Dictionary<int, string> dic)
			: base(elementName)
		{
			PCM.ChangeEvent += (SoundData sd) =>
			{
				float volume = sd.GetVolume();
				MixerVolume.Set(Manager.Voice.Mixer_, MixerVolume.Names.PCMVolume, volume);
			};
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			PCM.Switch = true;
			PCM.Volume = 100;
		}

		public override void Read(string rootName, XmlDocument xml)
		{
			try
			{
				XmlNodeList xmlNodeList = null;
				string text = rootName + "/" + elementName + "/";
				xmlNodeList = xml.SelectNodes(text + "PCM");
				if (xmlNodeList != null)
				{
					XmlElement xmlElement = xmlNodeList.Item(0) as XmlElement;
					if (xmlElement != null)
					{
						PCM.Parse(xmlElement.InnerText);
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
			writer.WriteStartElement(elementName);
			writer.WriteStartElement("PCM");
			writer.WriteValue(PCM);
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}
}
