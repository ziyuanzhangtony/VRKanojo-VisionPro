using System.IO;
using System.Security.Cryptography;
using System.Text;

public class AesCryptography
{
	private const string AesInitVector = "1234567890abcdefghujklmnopqrstuv";

	private const string AesKey = "piyopiyopiyopiyopiyopiyopiyopiyo";

	private const int BlockSize = 256;

	private const int KeySize = 256;

	public byte[] Encrypt(byte[] binData)
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] bytes = Encoding.UTF8.GetBytes("piyopiyopiyopiyopiyopiyopiyopiyo");
		byte[] bytes2 = Encoding.UTF8.GetBytes("1234567890abcdefghujklmnopqrstuv");
		ICryptoTransform transform = rijndaelManaged.CreateEncryptor(bytes, bytes2);
		MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			cryptoStream.Write(binData, 0, binData.Length);
		}
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	public byte[] Decrypt(byte[] binData)
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] bytes = Encoding.UTF8.GetBytes("piyopiyopiyopiyopiyopiyopiyopiyo");
		byte[] bytes2 = Encoding.UTF8.GetBytes("1234567890abcdefghujklmnopqrstuv");
		ICryptoTransform transform = rijndaelManaged.CreateDecryptor(bytes, bytes2);
		byte[] array = new byte[binData.Length];
		using (MemoryStream stream = new MemoryStream(binData))
		{
			using (CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read))
			{
				cryptoStream.Read(array, 0, array.Length);
				return array;
			}
		}
	}
}
