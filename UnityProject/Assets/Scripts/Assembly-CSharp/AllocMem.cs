using UnityEngine;

[ExecuteInEditMode]
public class AllocMem : MonoBehaviour
{
	public bool show = true;

	public bool showFPS = true;

	public bool showInEditor;

	public Vector2 drawPos = Vector2.zero;

	private float lastCollect;

	private float lastCollectNum;

	private float delta;

	private float lastDeltaTime;

	private int allocRate;

	private int lastAllocMemory;

	private float lastAllocSet = -9999f;

	private int allocMem;

	private int collectAlloc;

	private int peakAlloc;
}
