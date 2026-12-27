using Manager;
using UnityEngine;

public class VRKanojoKeybordCameraControl : MonoBehaviour
{
	private void Update()
	{
		VK_Input.ChangeCameraRigMoveType();
		Vector3 vector = VK_Input.PosMove_L();
		Vector3 vector2 = VK_Input.RotYPosYMove_R();
		vector.y += vector2.x;
		base.transform.Rotate(0f, vector2.y, 0f);
		float y = VR_Manager.CenterEye.rotation.eulerAngles.y;
		base.transform.position += Quaternion.Euler(0f, y, 0f) * vector;
	}
}
