using UnityEngine;
using UnityEngine.UI;
using net.krej.AutoQualityChooser;
using net.krej.FPSCounter;
using net.krej.Singleton;

public class BenchmarkSummaryText : MonoBehaviour
{
	public ParticleSystem particles;

	private Text text;

	private string currentLine;

	private string oldLines;

	private int maxParticles;

	private void Start()
	{
		text = GetComponent<Text>();
	}

	private void Update()
	{
		maxParticles = Mathf.Max(maxParticles, particles.particleCount);
		currentLine = string.Format("Quality: {0} - {1} particles, {2}FPS \n", QualityChanger.GetCurrentQualityName(), maxParticles, net.krej.Singleton.Singleton<FramerateCounter>.Instance.currentFrameRate.ToString("0.0"));
		text.text = oldLines + currentLine;
	}

	public void GoToNextLine()
	{
		oldLines += currentLine;
	}
}
