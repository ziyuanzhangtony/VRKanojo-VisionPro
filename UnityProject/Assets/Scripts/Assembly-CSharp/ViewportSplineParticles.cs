using ParticlePlayground;
using PlaygroundSplines;
using UnityEngine;

public class ViewportSplineParticles : MonoBehaviour
{
	public PlaygroundParticlesC particles;

	public float screenOffset;

	private PlaygroundSpline spline;

	private Camera mainCamera;

	private int currentScreenX;

	private int currentScreenY;

	private float prevScreenOffset;

	private void Start()
	{
		mainCamera = Camera.main;
		particles.particleSystemTransform.parent = mainCamera.transform;
		particles.shurikenParticleSystem.simulationSpace = ParticleSystemSimulationSpace.Local;
		spline = new GameObject("Viewport Spline", typeof(PlaygroundSpline)).GetComponent<PlaygroundSpline>();
		spline.Loop = true;
		spline.Reset();
		spline.SetControlPointMode(0, BezierControlPointMode.Free);
		spline.SetControlPointMode(1, BezierControlPointMode.Free);
		spline.AddNode();
		spline.AddNode();
		spline.AddNode();
		currentScreenX = Screen.width;
		currentScreenY = Screen.height;
		SetViewportNodes();
		particles.splines.Add(spline);
		particles.source = SOURCEC.Spline;
		prevScreenOffset = screenOffset;
	}

	private void Update()
	{
		if (currentScreenX != Screen.width || currentScreenY != Screen.height || prevScreenOffset != screenOffset)
		{
			currentScreenX = Screen.width;
			currentScreenY = Screen.height;
			prevScreenOffset = screenOffset;
			SetViewportNodes();
		}
	}

	private void SetViewportNodes()
	{
		Vector3[] array = new Vector3[13];
		array[0] = mainCamera.ViewportToWorldPoint(new Vector3(0f + screenOffset, 0f + screenOffset, 10f));
		array[3] = mainCamera.ViewportToWorldPoint(new Vector3(0f + screenOffset, 1f - screenOffset, 10f));
		array[6] = mainCamera.ViewportToWorldPoint(new Vector3(1f - screenOffset, 1f - screenOffset, 10f));
		array[9] = mainCamera.ViewportToWorldPoint(new Vector3(1f - screenOffset, 0f + screenOffset, 10f));
		array[12] = mainCamera.ViewportToWorldPoint(new Vector3(0f + screenOffset, 0f + screenOffset, 10f));
		array[1] = mainCamera.ViewportToWorldPoint(new Vector3(0f + screenOffset, 0.5f, 10f));
		array[2] = mainCamera.ViewportToWorldPoint(new Vector3(0f + screenOffset, 0.5f, 10f));
		array[4] = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f - screenOffset, 10f));
		array[5] = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f - screenOffset, 10f));
		array[7] = mainCamera.ViewportToWorldPoint(new Vector3(1f - screenOffset, 0.5f, 10f));
		array[8] = mainCamera.ViewportToWorldPoint(new Vector3(1f - screenOffset, 0.5f, 10f));
		array[10] = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0f + screenOffset, 10f));
		array[11] = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0f + screenOffset, 10f));
		spline.SetPoints(array);
	}
}
