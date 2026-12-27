using UnityEngine;

public class VRUIMove : MonoBehaviour
{
	[SerializeField]
	private Transform _target;

	[SerializeField]
	private Vector3 _position = Vector3.zero;

	[SerializeField]
	private Vector3 _scale = Vector3.zero;

	[SerializeField]
	private bool changePos;

	[SerializeField]
	private bool changeScale;

	private GameObject _UITarget;

	private bool moveStartFlag;

	[SerializeField]
	private bool startSetUI = true;

	private void Awake()
	{
		if (!changePos)
		{
			_position.x = 0f;
			_position.y = 0f;
			_position.z = 0.35f;
		}
		if (!changeScale)
		{
			_scale.x = (_scale.y = (_scale.z = 0.0007f));
		}
		if (null == _target)
		{
			_target = Camera.main.transform;
		}
		moveStartFlag = false;
		if (startSetUI && (bool)_target)
		{
			_UITarget = _target.parent.FindChild("UITarget").gameObject;
			base.gameObject.transform.position = _UITarget.transform.position;
			base.gameObject.transform.rotation = _UITarget.transform.rotation;
			base.transform.localScale = new Vector3(_scale.x, _scale.y, _scale.z);
		}
	}

	private void LateUpdate()
	{
		if (!moveStartFlag)
		{
			moveStartFlag = true;
			if (!startSetUI && (bool)_target && (bool)_target.parent.FindChild("UITarget"))
			{
				_UITarget = _target.parent.FindChild("UITarget").gameObject;
				base.gameObject.transform.position = _UITarget.transform.position;
				base.gameObject.transform.rotation = _UITarget.transform.rotation;
				base.transform.localScale = new Vector3(_scale.x, _scale.y, _scale.z);
			}
		}
		else if (null != _UITarget)
		{
			if ((bool)_target)
			{
				_UITarget.transform.localPosition = new Vector3(_target.localPosition.x + _position.x, _target.localPosition.y + _position.y, _target.localPosition.z + _position.z);
			}
			base.transform.localScale = new Vector3(_scale.x, _scale.y, _scale.z);
			base.gameObject.transform.position = _UITarget.transform.position;
			base.gameObject.transform.rotation = _UITarget.transform.rotation;
		}
	}

	public void SetTarget(Transform target)
	{
		_target = target;
	}
}
