public class ButtonRegulate
{
	public bool IsOn;

	public bool IsCheck()
	{
		if (IsOn)
		{
			return false;
		}
		return true;
	}
}
