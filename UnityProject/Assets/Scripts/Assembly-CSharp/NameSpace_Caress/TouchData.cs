using System;

namespace NameSpace_Caress
{
	[Serializable]
	public class TouchData
	{
		public string name;

		public BodyTouch.PART bodyType;

		public BodyTouch.SIDE bodySide;

		public int technique;

		public string animeName;

		public string bodyLayerName;

		public string movePrefix;

		public float moveRate;

		public float xtcRate;

		public bool xtcEnable;

		public string attachNullL;

		public string attachNullR;

		public bool item;

		public string moveNo { get; private set; }

		public string moveUp { get; private set; }

		public string moveDown { get; private set; }

		public string moveLeft { get; private set; }

		public string moveRight { get; private set; }

		public string moveForward { get; private set; }

		public string moveBack { get; private set; }

		public void Setup()
		{
			moveNo = movePrefix + "_No";
			moveUp = movePrefix + "_Up";
			moveDown = movePrefix + "_Down";
			moveLeft = movePrefix + "_Left";
			moveRight = movePrefix + "_Right";
			moveForward = movePrefix + "_Forward";
			moveBack = movePrefix + "_Back";
		}
	}
}
