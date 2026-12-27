using System.IO;
using System.Text;

public class CryptoAssist
{
	private byte[] desKey;

	private byte[] desIV;

	public byte[] Key
	{
		get
		{
			return desKey;
		}
	}

	public byte[] IV
	{
		get
		{
			return desIV;
		}
	}

	public CryptoAssist()
	{
		desKey = Encoding.UTF8.GetBytes("1234567890abcdefghujklmn");
		desIV = Encoding.UTF8.GetBytes("12345678");
		if (!Load(UserData.Path + "crypt/data.dat"))
		{
		}
	}

	public bool Load(string fileName)
	{
		bool result = false;
		if (File.Exists(fileName))
		{
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				byte[] array = new byte[0];
				array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				int i = 0;
				int num;
				for (num = 24; i < num; i++)
				{
					desKey[i] += array[i];
				}
				num += 8;
				int num2 = 0;
				while (i < num)
				{
					desIV[num2] += array[i];
					i++;
					num2++;
				}
				result = true;
			}
		}
		return result;
	}
}
