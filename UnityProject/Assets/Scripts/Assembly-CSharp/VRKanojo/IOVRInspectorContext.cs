namespace VRKanojo
{
	public interface IOVRInspectorContext
	{
		void SetContextActive(OVRInspector inspector, int subContextID, bool active);

		void BuildUI(OVRInspector inspector, int subContextID);

		string GetName(int subContextID);
	}
}
