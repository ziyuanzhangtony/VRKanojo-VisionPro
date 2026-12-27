using System.Xml;

public static class XML_Utility
{
	public static bool GetAttribute(ref string val, XmlNode node, string attributeName)
	{
		XmlNode xmlNode = node.Attributes[attributeName];
		if (xmlNode != null)
		{
			val = xmlNode.Value;
			return true;
		}
		return false;
	}

	public static bool GetAttribute(ref int val, XmlNode node, string attributeName)
	{
		XmlNode xmlNode = node.Attributes[attributeName];
		if (xmlNode != null)
		{
			val = int.Parse(xmlNode.Value);
			return true;
		}
		return false;
	}

	public static bool GetAttribute(ref float val, XmlNode node, string attributeName)
	{
		XmlNode xmlNode = node.Attributes[attributeName];
		if (xmlNode != null)
		{
			val = float.Parse(xmlNode.Value);
			return true;
		}
		return false;
	}

	public static bool GetAttribute(ref bool val, XmlNode node, string attributeName)
	{
		XmlNode xmlNode = node.Attributes[attributeName];
		if (xmlNode != null)
		{
			val = bool.Parse(xmlNode.Value);
			return true;
		}
		return false;
	}

	public static XmlAttribute AddAttribute(XmlDocument xml, XmlNode node, string attributeName, string val)
	{
		XmlAttribute xmlAttribute = xml.CreateAttribute(attributeName);
		xmlAttribute.Value = val;
		node.Attributes.Append(xmlAttribute);
		return xmlAttribute;
	}

	public static XmlAttribute AddAttribute(XmlDocument xml, XmlNode node, string attributeName, int val)
	{
		XmlAttribute xmlAttribute = xml.CreateAttribute(attributeName);
		xmlAttribute.Value = val.ToString();
		node.Attributes.Append(xmlAttribute);
		return xmlAttribute;
	}

	public static XmlAttribute AddAttribute(XmlDocument xml, XmlNode node, string attributeName, float val)
	{
		XmlAttribute xmlAttribute = xml.CreateAttribute(attributeName);
		xmlAttribute.Value = val.ToString();
		node.Attributes.Append(xmlAttribute);
		return xmlAttribute;
	}

	public static XmlNode SearchNode(XmlDocument xml, string name)
	{
		XmlNodeList elementsByTagName = xml.GetElementsByTagName(name);
		if (elementsByTagName.Count == 1)
		{
			return elementsByTagName[0];
		}
		if (elementsByTagName.Count > 1)
		{
			Debug.LogWarning("複数の[" + name + "]が見つかりました。");
			return elementsByTagName[0];
		}
		return null;
	}

	public static XmlNode SearchNode(XmlNode node, string name)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.Name == name)
			{
				return childNode;
			}
		}
		XmlNode xmlNode2 = null;
		foreach (XmlNode childNode2 in node.ChildNodes)
		{
			xmlNode2 = SearchNode(childNode2, name);
			if (xmlNode2 != null)
			{
				return xmlNode2;
			}
		}
		return null;
	}
}
