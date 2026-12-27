using ASA;
using Manager;
using UnityEngine;
using VRKanojoTouch;

namespace NameSpace_Caress
{
	internal class HandGrabbed
	{
		private Hand hand;

		private AttachAnimeObj attach;

		private Transform grabbedTrans;

		private Animator femaleAnimator;

		private TouchData data;

		private Vector3 move;

		private Hand.HANDEDNESS handedness;

		public TouchData Data
		{
			get
			{
				return data;
			}
		}

		public HandGrabbed(Animator femaleAnimator, AttachAnimeObj attach, Hand hand, Transform grabbedTrans, TouchData data)
		{
			this.femaleAnimator = femaleAnimator;
			this.hand = hand;
			this.attach = attach;
			this.grabbedTrans = grabbedTrans;
			this.data = data;
			handedness = hand.Handedness;
			Setup();
		}

		public HandGrabbed(Animator femaleAnimator, AttachAnimeObj attach, Hand.HANDEDNESS handedness, Transform grabbedTrans, TouchData data)
		{
			this.femaleAnimator = femaleAnimator;
			hand = null;
			this.attach = attach;
			this.grabbedTrans = grabbedTrans;
			this.data = data;
			this.handedness = handedness;
			Setup();
		}

		private void Setup()
		{
			BodyTouch.SIDE sIDE = ((handedness != Hand.HANDEDNESS.L) ? BodyTouch.SIDE.R : BodyTouch.SIDE.L);
			attach.gameObject.SetActive(true);
			Vector3 zero = Vector3.zero;
			switch (sIDE)
			{
			case BodyTouch.SIDE.L:
			{
				Transform trans2 = ASA_Utility.FindTransform(femaleAnimator.transform, data.attachNullL);
				attach.Attach(trans2, Vector3.zero, zero);
				break;
			}
			case BodyTouch.SIDE.R:
			{
				Transform trans = ASA_Utility.FindTransform(femaleAnimator.transform, data.attachNullR);
				attach.Attach(trans, Vector3.zero, zero);
				break;
			}
			}
			ChangeAnime(sIDE);
			attach.ShowItem(data.item);
		}

		private void ChangeAnime(BodyTouch.SIDE handType)
		{
			string text = data.animeName;
			if (data.bodySide != BodyTouch.SIDE.NONE)
			{
				if (data.bodySide == BodyTouch.SIDE.L)
				{
					text += "L";
				}
				else if (data.bodySide == BodyTouch.SIDE.R)
				{
					text += "R";
				}
				switch (handType)
				{
				case BodyTouch.SIDE.L:
					text += "_HandL";
					break;
				case BodyTouch.SIDE.R:
					text += "_HandR";
					break;
				}
			}
			attach.Play(text);
			int layerIndex = femaleAnimator.GetLayerIndex(data.bodyLayerName);
			if (layerIndex >= 0)
			{
				if (data.bodyType == BodyTouch.PART.BUST)
				{
					femaleAnimator.SetLayerWeight(layerIndex, 1f);
				}
				femaleAnimator.Play(text, layerIndex);
			}
		}

		public void Update(ref float add_xtc, ref bool xtc_enable, ref float asokoMove)
		{
			float num = 0f;
			Vector3 zero = Vector3.zero;
			if (null != hand)
			{
				TrackedController controller = TrackedController.GetController(hand.Handedness);
				zero = controller.GetWorldControllerVelocity;
			}
			else
			{
				Vector2 vector = Vector2.zero;
				if (handedness == Hand.HANDEDNESS.L)
				{
					vector = VK_Input.GazeTouchMove_L();
				}
				else if (handedness == Hand.HANDEDNESS.R)
				{
					vector = VK_Input.GazeTouchMove_R();
				}
				zero = new Vector3(vector.x, vector.y, 0f);
				zero = VR_Manager.CenterEye.rotation * zero;
			}
			Vector3 vector2 = zero * Time.deltaTime;
			Quaternion quaternion = Quaternion.Inverse(grabbedTrans.rotation);
			vector2 = quaternion * vector2;
			num = vector2.magnitude * data.xtcRate;
			move += vector2 * data.moveRate;
			float num2 = Mathf.Abs(move.x) + Mathf.Abs(move.y) + Mathf.Abs(move.z);
			if (num2 > 1f)
			{
				move.x /= num2;
				move.y /= num2;
				move.z /= num2;
			}
			float num3 = Mathf.Clamp01(1f - num2);
			femaleAnimator.SetFloat(data.moveNo, num3);
			femaleAnimator.SetFloat(data.moveUp, Mathf.Clamp01(move.y));
			femaleAnimator.SetFloat(data.moveDown, Mathf.Clamp01(0f - move.y));
			femaleAnimator.SetFloat(data.moveLeft, Mathf.Clamp01(move.x));
			femaleAnimator.SetFloat(data.moveRight, Mathf.Clamp01(0f - move.x));
			femaleAnimator.SetFloat(data.moveForward, Mathf.Clamp01(move.z));
			femaleAnimator.SetFloat(data.moveBack, Mathf.Clamp01(0f - move.z));
			attach.SetFloat(data.moveNo, num3);
			attach.SetFloat(data.moveUp, Mathf.Clamp01(move.y));
			attach.SetFloat(data.moveDown, Mathf.Clamp01(0f - move.y));
			attach.SetFloat(data.moveLeft, Mathf.Clamp01(move.x));
			attach.SetFloat(data.moveRight, Mathf.Clamp01(0f - move.x));
			attach.SetFloat(data.moveForward, Mathf.Clamp01(move.z));
			attach.SetFloat(data.moveBack, Mathf.Clamp01(0f - move.z));
			add_xtc += num;
			xtc_enable |= data.xtcEnable;
			if (data.bodyType == BodyTouch.PART.ASOKO)
			{
				asokoMove += vector2.magnitude;
			}
		}

		public void Detach()
		{
			if (data.bodyType == BodyTouch.PART.BUST)
			{
				int layerIndex = femaleAnimator.GetLayerIndex(data.bodyLayerName);
				femaleAnimator.SetLayerWeight(layerIndex, 0f);
			}
			attach.Detach();
			attach.gameObject.SetActive(false);
		}
	}
}
