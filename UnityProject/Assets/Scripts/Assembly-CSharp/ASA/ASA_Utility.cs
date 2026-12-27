using System;
using System.IO;
using System.Xml;
using UnityEngine;

namespace ASA
{
	public class ASA_Utility
	{
		public static string AssetBundlePath(string file)
		{
			return Application.streamingAssetsPath + "/" + file;
		}

		public static UnityEngine.Object CreateResourceInstance(string file)
		{
			UnityEngine.Object obj = Resources.Load(file);
			if (obj == null)
			{
				Debug.LogWarning("見つかりません:" + file);
			}
			return UnityEngine.Object.Instantiate(obj);
		}

		public static UnityEngine.Object CreateResourceInstance(string file, string name)
		{
			UnityEngine.Object obj = Resources.Load(file);
			if (obj == null)
			{
				Debug.LogWarning("見つかりません:" + file);
			}
			obj.name = name;
			return UnityEngine.Object.Instantiate(obj);
		}

		public static UnityEngine.Object CreateResourceInstance(string file, Vector3 pos, Quaternion rot)
		{
			UnityEngine.Object obj = Resources.Load(file);
			if (obj == null)
			{
				Debug.LogWarning("見つかりません:" + file);
			}
			return UnityEngine.Object.Instantiate(obj, pos, rot);
		}

		public static Type CreateResourceInstance<Type>(string file) where Type : UnityEngine.Object
		{
			Type val = Resources.Load<Type>(file);
			if (val == null)
			{
				Debug.LogWarning("見つかりません:" + file);
			}
			return UnityEngine.Object.Instantiate(val);
		}

		public static Type CreateResourceInstance<Type>(string file, string name) where Type : UnityEngine.Object
		{
			Type val = Resources.Load<Type>(file);
			if (val == null)
			{
				Debug.LogWarning("見つかりません:" + file);
			}
			val.name = name;
			return UnityEngine.Object.Instantiate(val);
		}

		public static Type CreateResourceInstance<Type>(string file, Vector3 pos, Quaternion rot) where Type : UnityEngine.Object
		{
			Type val = Resources.Load<Type>(file);
			if (val == null)
			{
				Debug.LogWarning("見つかりません:" + file);
			}
			return (Type)UnityEngine.Object.Instantiate(val, pos, rot);
		}

		public static UnityEngine.Object LoadAssetBundle(string bundleName, string objName, bool createInstence = false)
		{
			string text = AssetBundlePath(bundleName);
			AssetBundle assetBundle = null;
			assetBundle = AssetBundle.LoadFromFile(text);
			if (assetBundle == null)
			{
				Debug.LogWarning(text + "が読めません");
				return null;
			}
			UnityEngine.Object obj = assetBundle.LoadAsset<UnityEngine.Object>(objName);
			if (obj == null)
			{
				Debug.LogWarning(text + " : " + objName + "が読めません");
				assetBundle.Unload(false);
				return null;
			}
			if (createInstence)
			{
				obj = UnityEngine.Object.Instantiate(obj);
			}
			assetBundle.Unload(false);
			return obj;
		}

		public static T LoadAssetBundle<T>(string bundleName, string objName, bool createInstence = false) where T : UnityEngine.Object
		{
			string text = Application.streamingAssetsPath + "/" + bundleName;
			if (!File.Exists(text))
			{
				Debug.LogWarning(text + "がありません");
				return (T)null;
			}
			AssetBundle assetBundle = AssetBundle.LoadFromFile(text);
			if (assetBundle == null)
			{
				Debug.LogWarning(text + "が読めません");
				return (T)null;
			}
			T val = assetBundle.LoadAsset<T>(objName);
			if (val == null)
			{
				Debug.LogWarning(text + " : " + objName + "が読めません");
				assetBundle.Unload(false);
				return (T)null;
			}
			if (createInstence)
			{
				val = UnityEngine.Object.Instantiate(val);
			}
			assetBundle.Unload(false);
			return val;
		}

		public static GameObject FindGameObject(GameObject obj, string name)
		{
			Transform transform = FindTransform(obj.transform, name);
			return (!(transform != null)) ? null : transform.gameObject;
		}

		public static Type FindComponent<Type>(string name) where Type : Component
		{
			GameObject gameObject = GameObject.Find(name);
			if (gameObject != null)
			{
				return gameObject.GetComponent<Type>();
			}
			return (Type)null;
		}

		public static Type FindComponent<Type>(GameObject obj, string name) where Type : Component
		{
			Transform transform = FindTransform(obj.transform, name);
			GameObject gameObject = ((!(transform != null)) ? null : transform.gameObject);
			if ((bool)gameObject)
			{
				return gameObject.GetComponent<Type>();
			}
			return (Type)null;
		}

		public static Type GetComponent<Type>(GameObject obj) where Type : Component
		{
			return obj.GetComponent<Type>();
		}

		public static Transform FindTransform(Transform transform, string name)
		{
			Transform transform2 = null;
			if (transform.name == name)
			{
				return transform;
			}
			foreach (Transform item in transform)
			{
				transform2 = FindTransform(item, name);
				if (transform2 != null)
				{
					return transform2;
				}
			}
			return null;
		}

		public static Transform FindTransform_Partial(Transform transform, string name)
		{
			Transform transform2 = null;
			if (transform.name.IndexOf(name) != -1)
			{
				return transform;
			}
			foreach (Transform item in transform)
			{
				transform2 = FindTransform_Partial(item, name);
				if (transform2 != null)
				{
					return transform2;
				}
			}
			return null;
		}

		public static byte[] LoadBinary(string file)
		{
			FileStream input = new FileStream(file, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(input);
			byte[] result = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
			binaryReader.Close();
			return result;
		}

		public static void Tex2D_to_PNG(Texture2D tex, string path)
		{
			byte[] array = tex.EncodeToPNG();
			FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
		}

		public static float SpringInterpolation(float now, float goal, float K, float sec, float maxSpeed, float minSpeed)
		{
			float num = goal - now;
			float a = num * K * sec;
			a = ((!(num >= 0f)) ? Mathf.Max(a, num) : Mathf.Min(a, num));
			if (maxSpeed > 0f)
			{
				float num2 = maxSpeed * sec;
				if (Mathf.Abs(a) > num2)
				{
					a = ((!(a >= 0f)) ? (0f - num2) : num2);
				}
			}
			float num3 = minSpeed * sec;
			if (Mathf.Abs(a) < num3)
			{
				a = ((!(a >= 0f)) ? (0f - num3) : num3);
			}
			if (Mathf.Abs(goal - now) <= Mathf.Abs(a))
			{
				return goal;
			}
			return now += a;
		}

		public static float SpringInterpolation(float now, float goal, float K, float sec)
		{
			return SpringInterpolation(now, goal, K, sec, float.MaxValue, float.MinValue);
		}

		public static bool SpringInterpolation(ref float now, float goal, float K, float sec, float minSpeed)
		{
			if (Mathf.Abs(goal - (now = SpringInterpolation(now, goal, K, sec, float.MaxValue, minSpeed))) <= minSpeed * Time.deltaTime)
			{
				now = goal;
				return true;
			}
			return false;
		}

		public static float SpeedInterpolation(float now, float goal, float speed)
		{
			float num = speed * Time.deltaTime;
			float value = goal - now;
			value = Mathf.Clamp(value, 0f - num, num);
			return now + value;
		}

		public static float TweenLinear(float nowTime, float endTime, float startVal, float changeVal)
		{
			return changeVal * nowTime / endTime + startVal;
		}

		public static float TweenEasyInQuad(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			return changeVal * nowTime * nowTime + startVal;
		}

		public static float TweenEasyOutQuad(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			return (0f - changeVal) * nowTime * (nowTime - 2f) + startVal;
		}

		public static float TweenQuad(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime / 2f;
			if (nowTime < 1f)
			{
				return changeVal / 2f * nowTime * nowTime + startVal;
			}
			nowTime--;
			return (0f - changeVal) / 2f * (nowTime * (nowTime - 2f) - 1f) + startVal;
		}

		public static float TweenEasyInCubic(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			return changeVal * nowTime * nowTime * nowTime + startVal;
		}

		public static float TweenEasyOutCubic(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			nowTime--;
			return changeVal * (nowTime * nowTime * nowTime + 1f) + startVal;
		}

		public static float TweenCubic(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime / 2f;
			if (nowTime < 1f)
			{
				return changeVal / 2f * nowTime * nowTime * nowTime + startVal;
			}
			nowTime -= 2f;
			return changeVal / 2f * (nowTime * nowTime * nowTime + 2f) + startVal;
		}

		public static float TweenEasyInQuart(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			return changeVal * nowTime * nowTime * nowTime * nowTime + startVal;
		}

		public static float TweenEasyOutQuart(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			nowTime--;
			return (0f - changeVal) * (nowTime * nowTime * nowTime * nowTime - 1f) + startVal;
		}

		public static float TweenQuart(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime / 2f;
			if (nowTime < 1f)
			{
				return changeVal / 2f * nowTime * nowTime * nowTime * nowTime + startVal;
			}
			nowTime -= 2f;
			return (0f - changeVal) / 2f * (nowTime * nowTime * nowTime * nowTime - 2f) + startVal;
		}

		public static float TweenEasyInQuint(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			return changeVal * nowTime * nowTime * nowTime * nowTime * nowTime + startVal;
		}

		public static float TweenEasyOutQuint(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			nowTime--;
			return changeVal * (nowTime * nowTime * nowTime * nowTime * nowTime + 1f) + startVal;
		}

		public static float TweenQuint(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime / 2f;
			if (nowTime < 1f)
			{
				return changeVal / 2f * nowTime * nowTime * nowTime * nowTime * nowTime + startVal;
			}
			nowTime -= 2f;
			return changeVal / 2f * (nowTime * nowTime * nowTime * nowTime * nowTime + 2f) + startVal;
		}

		public static float TweenEasyInSine(float nowTime, float endTime, float startVal, float changeVal)
		{
			return (0f - changeVal) * Mathf.Cos(nowTime / endTime * ((float)Math.PI / 2f)) + changeVal + startVal;
		}

		public static float TweenEasyOutSine(float nowTime, float endTime, float startVal, float changeVal)
		{
			return changeVal * Mathf.Sin(nowTime / endTime * ((float)Math.PI / 2f)) + startVal;
		}

		public static float TweenSine(float nowTime, float endTime, float startVal, float changeVal)
		{
			return (0f - changeVal) / 2f * (Mathf.Cos((float)Math.PI * nowTime / endTime) - 1f) + startVal;
		}

		public static float TweenEasyInExpo(float nowTime, float endTime, float startVal, float changeVal)
		{
			return changeVal * Mathf.Pow(2f, 10f * (nowTime / endTime - 1f)) + startVal;
		}

		public static float TweenEasyOutExpo(float nowTime, float endTime, float startVal, float changeVal)
		{
			return changeVal * (0f - Mathf.Pow(2f, -10f * nowTime / endTime) + 1f) + startVal;
		}

		public static float TweenExpo(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime / 2f;
			if (nowTime < 1f)
			{
				return changeVal / 2f * Mathf.Pow(2f, 10f * (nowTime - 1f)) + startVal;
			}
			nowTime--;
			return changeVal / 2f * (0f - Mathf.Pow(2f, -10f * nowTime) + 2f) + startVal;
		}

		public static float TweenEasyInCirc(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			return (0f - changeVal) * (Mathf.Sqrt(1f - nowTime * nowTime) - 1f) + startVal;
		}

		public static float TweenEasyOutCirc(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime;
			nowTime--;
			return changeVal * Mathf.Sqrt(1f - nowTime * nowTime) + startVal;
		}

		public static float TweenCirc(float nowTime, float endTime, float startVal, float changeVal)
		{
			nowTime /= endTime / 2f;
			if (nowTime < 1f)
			{
				return (0f - changeVal) / 2f * (Mathf.Sqrt(1f - nowTime * nowTime) - 1f) + startVal;
			}
			nowTime -= 2f;
			return changeVal / 2f * (Mathf.Sqrt(1f - nowTime * nowTime) + 1f) + startVal;
		}

		public static bool XML_GetAttribute(ref string val, XmlNode node, string attributeName)
		{
			XmlNode xmlNode = node.Attributes[attributeName];
			if (xmlNode != null)
			{
				val = xmlNode.Value;
				return true;
			}
			return false;
		}

		public static bool XML_GetAttribute(ref int val, XmlNode node, string attributeName)
		{
			XmlNode xmlNode = node.Attributes[attributeName];
			if (xmlNode != null)
			{
				val = int.Parse(xmlNode.Value);
				return true;
			}
			return false;
		}

		public static bool XML_GetAttribute(ref float val, XmlNode node, string attributeName)
		{
			XmlNode xmlNode = node.Attributes[attributeName];
			if (xmlNode != null)
			{
				val = float.Parse(xmlNode.Value);
				return true;
			}
			return false;
		}

		public static bool XML_GetAttribute(ref bool val, XmlNode node, string attributeName)
		{
			XmlNode xmlNode = node.Attributes[attributeName];
			if (xmlNode != null)
			{
				val = bool.Parse(xmlNode.Value);
				return true;
			}
			return false;
		}

		public static XmlAttribute XML_AddAttribute(XmlDocument xml, XmlNode node, string attributeName, string val)
		{
			XmlAttribute xmlAttribute = xml.CreateAttribute(attributeName);
			xmlAttribute.Value = val;
			node.Attributes.Append(xmlAttribute);
			return xmlAttribute;
		}

		public static XmlAttribute XML_AddAttribute(XmlDocument xml, XmlNode node, string attributeName, int val)
		{
			XmlAttribute xmlAttribute = xml.CreateAttribute(attributeName);
			xmlAttribute.Value = val.ToString();
			node.Attributes.Append(xmlAttribute);
			return xmlAttribute;
		}

		public static XmlAttribute XML_AddAttribute(XmlDocument xml, XmlNode node, string attributeName, float val)
		{
			XmlAttribute xmlAttribute = xml.CreateAttribute(attributeName);
			xmlAttribute.Value = val.ToString();
			node.Attributes.Append(xmlAttribute);
			return xmlAttribute;
		}

		public static XmlNode XML_SearchNode(XmlDocument xml, string name)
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

		public static XmlNode XML_SearchNode(XmlNode node, string name)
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
				xmlNode2 = XML_SearchNode(childNode2, name);
				if (xmlNode2 != null)
				{
					return xmlNode2;
				}
			}
			return null;
		}

		public static Texture2D LoadPNG(string path)
		{
			Texture2D texture2D = null;
			FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
			if (fileStream == null)
			{
				return null;
			}
			BinaryReader binaryReader = new BinaryReader(fileStream);
			byte[] data = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
			binaryReader.Close();
			texture2D = new Texture2D(1, 1);
			texture2D.LoadImage(data);
			return texture2D;
		}

		public static Texture LoadResourcesPNG(string path)
		{
			return Resources.Load<Texture2D>(path);
		}

		public static string RemoveCloneSentence(string name)
		{
			int num = name.LastIndexOf("(Clone)");
			if (num != -1)
			{
				return name.Substring(0, num);
			}
			return name;
		}

		public static string RemoveInstanceSentence(string name)
		{
			int num = name.LastIndexOf(" (Instance)");
			if (num != -1)
			{
				return name.Substring(0, num);
			}
			return name;
		}

		public static void PathSplit(string fullPath, out string path, out string name, out string ext)
		{
			path = string.Empty;
			name = string.Empty;
			ext = string.Empty;
			int num = fullPath.LastIndexOf('.');
			if (num != -1)
			{
				ext = fullPath.Substring(num + 1);
			}
			int num2 = fullPath.LastIndexOf('\\');
			if (num2 == -1)
			{
				num2 = fullPath.LastIndexOf('/');
			}
			if (num2 != -1)
			{
				if (num != -1)
				{
					name = fullPath.Substring(num2 + 1, num - num2 - 1);
				}
				else
				{
					name = fullPath.Substring(num2 + 1);
				}
				path = fullPath.Substring(0, num2 + 1);
			}
		}

		public static float Vector3_ToYaw(Vector3 v)
		{
			float magnitude = v.magnitude;
			if (magnitude == 0f)
			{
				return 0f;
			}
			float y = v.x / magnitude;
			float x = v.z / magnitude;
			return Mathf.Atan2(y, x) * 57.29578f;
		}

		public static float Vector3_ToPitch(Vector3 v)
		{
			float magnitude = v.magnitude;
			if (magnitude == 0f)
			{
				return 0f;
			}
			float value = v.y / magnitude;
			value = Mathf.Clamp(value, -1f, 1f);
			return Mathf.Asin(0f - value) * 57.29578f;
		}

		public static void Vector3_ToYawPitch(Vector3 v, out float yaw, out float pitch)
		{
			yaw = Vector3_ToYaw(v);
			pitch = Vector3_ToPitch(v);
		}

		public static Vector3 Vector3_FromYawPitch(float yaw, float pitch)
		{
			float f = pitch * ((float)Math.PI / 180f);
			float f2 = yaw * ((float)Math.PI / 180f);
			Vector3 result = default(Vector3);
			result.x = Mathf.Cos(f) * Mathf.Sin(f2);
			result.y = 0f - Mathf.Sin(f);
			result.z = Mathf.Cos(f) * Mathf.Cos(f2);
			result.Normalize();
			return result;
		}

		public static Vector2 Vector2_FromAngle(float angle)
		{
			float f = (float)Math.PI / 180f * angle;
			Vector2 result = default(Vector2);
			result.x = Mathf.Cos(f);
			result.y = Mathf.Sin(f);
			return result;
		}

		public static float Vector2_ToAngle(Vector2 v)
		{
			if (v.x == 0f)
			{
				return 90f * ((!(v.y > 0f)) ? (-1f) : 1f);
			}
			if (v.y == 0f)
			{
				return (!(v.x > 0f)) ? 180f : 0f;
			}
			float num = Mathf.Atan(v.y / v.x);
			num = 57.29578f * num;
			if (v.y < 0f && v.x > 0f)
			{
				return num;
			}
			if ((v.y < 0f && v.x < 0f) || (v.y > 0f && v.x < 0f))
			{
				return num + 180f;
			}
			return num + 360f;
		}

		public static Vector3 RGBtoHSV(Color RGB)
		{
			Vector4 vector = new Vector4(0f, 0f, 0f, RGB.a);
			float num = Color_MinChannel(RGB);
			float num2 = Color_MaxChannel(RGB);
			float num3 = num2 - num;
			vector.z = num2;
			if (num3 != 0f)
			{
				vector.y = num3 / num2;
				Vector3 vector2 = new Vector3(RGB.r, RGB.g, RGB.b);
				Vector3 vector3 = new Vector3(num2, num2, num2);
				Vector3 vector4 = new Vector3(num3, num3, num3);
				Vector3 vector5 = ((vector3 - vector2) / 6f + vector4 / 2f) / num3;
				if (RGB.r == num2)
				{
					vector.x = vector5.z - vector5.y;
				}
				else if (RGB.g == num2)
				{
					vector.x = 1f / 3f + vector5.x - vector5.z;
				}
				else if (RGB.b == num2)
				{
					vector.x = 2f / 3f + vector5.y - vector5.x;
				}
				if (vector.x < 0f)
				{
					vector.x++;
				}
				if (vector.x > 1f)
				{
					vector.x--;
				}
			}
			return vector;
		}

		public static Color HSVtoRGB(Vector4 HSV)
		{
			Color color = new Color(HSV.z, HSV.z, HSV.z, HSV.w);
			float num = HSV.x * 6f;
			float num2 = Mathf.Floor(num);
			float num3 = HSV.z * (1f - HSV.y);
			float num4 = HSV.z * (1f - HSV.y * (num - num2));
			float num5 = HSV.z * (1f - HSV.y * (1f - (num - num2)));
			return (num2 == 0f) ? new Color(HSV.z, num5, num3, HSV.w) : ((num2 == 1f) ? new Color(num4, HSV.z, num3, HSV.w) : ((num2 == 2f) ? new Color(num3, HSV.z, num5, HSV.w) : ((num2 == 3f) ? new Color(num3, num4, HSV.z, HSV.w) : ((num2 != 4f) ? new Color(HSV.z, num3, num4, HSV.w) : new Color(num5, num3, HSV.z, HSV.w)))));
		}

		private static float Color_MinChannel(Color color)
		{
			float num = ((!(color.r < color.g)) ? color.g : color.r);
			return (!(num < color.b)) ? color.b : num;
		}

		private static float Color_MaxChannel(Color color)
		{
			float num = ((!(color.r > color.g)) ? color.g : color.r);
			return (!(num > color.b)) ? color.b : num;
		}

		public static bool CheckStride(float check, float lo, float hi)
		{
			return lo <= check && check <= hi;
		}

		public static bool CheckStride_Normal(float check, float lo, float hi)
		{
			if (lo < hi)
			{
				return lo <= check && check <= hi;
			}
			return lo - 1f <= check && check <= hi;
		}

		public static void MaterialAlpha(Material mat, float a)
		{
			Color color = mat.color;
			color.a = a;
			mat.color = color;
		}
	}
}
