using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Utility.Xml
{
	public class Control
	{
		private readonly string savePath;

		private readonly string saveName;

		private readonly string rootName;

		private List<Data> dataList = new List<Data>();

		public List<Data> DataList
		{
			get
			{
				return dataList;
			}
		}

		public Data this[int index]
		{
			get
			{
				return dataList[index];
			}
		}

		public Control(string savePath, string saveName, string rootName, List<Data> dataList)
		{
			this.savePath = savePath;
			this.saveName = saveName;
			this.rootName = rootName;
			this.dataList = dataList;
			Init();
		}

		public void Init()
		{
			foreach (Data data in dataList)
			{
				data.Init();
			}
		}

		public void Write()
		{
			string file = UserData.Create(savePath) + saveName;
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.Encoding = Encoding.UTF8;
			XmlWriter xmlWriter = null;
			try
			{
				xmlWriter = XmlWriter.Create(file, xmlWriterSettings);
				xmlWriter.WriteStartDocument();
				xmlWriter.WriteStartElement(rootName);
				foreach (Data data in dataList)
				{
					data.Write(xmlWriter);
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndDocument();
			}
			finally
			{
				if (xmlWriter != null)
				{
					xmlWriter.Close();
				}
			}
		}

		public void Read()
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				string text = UserData.Path + savePath + '/' + saveName;
				if (!System.IO.File.Exists(text))
				{
					return;
				}
				xmlDocument.Load(text);
				foreach (Data data in dataList)
				{
					data.Read(rootName, xmlDocument);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
			}
		}
	}
}
