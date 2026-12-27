using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class BenchMarkMain : MonoBehaviour
{
	private const float k_SmoothingCoef = 0.1f;

	public bool startCount;

	public float benchmarkValue;

	public float totalFrame_;

	public Progressbar BenchMarkProgressbar_;

	public GameObject BenchMarkStar0_;

	public GameObject BenchMarkStar1_;

	public GameObject BenchMarkStar2_;

	[SerializeField]
	private Text BenchMarkText_;

	[SerializeField]
	private Text BenchMarkFpsText_;

	private string defFpsText_ = string.Empty;

	private float fpsCount;

	private float m_DeltaTime;

	private void Start()
	{
		benchmarkValue = 0f;
		if ((bool)BenchMarkStar0_)
		{
			BenchMarkStar0_.SetActive(false);
		}
		if ((bool)BenchMarkStar1_)
		{
			BenchMarkStar1_.SetActive(false);
		}
		if ((bool)BenchMarkStar2_)
		{
			BenchMarkStar2_.SetActive(false);
		}
		if ((bool)BenchMarkProgressbar_)
		{
			BenchMarkProgressbar_.Value = 0;
		}
		if ((bool)BenchMarkFpsText_)
		{
			defFpsText_ = BenchMarkFpsText_.text;
		}
	}

	private void Update()
	{
		if (startCount)
		{
			if (null != BenchMarkProgressbar_)
			{
				BenchMarkProgressbar_.Value = (int)(totalFrame_ / 30f * 100f);
				totalFrame_ += Time.deltaTime;
				return;
			}
			m_DeltaTime += (Time.deltaTime - m_DeltaTime) * 0.1f;
			float num = 1f / m_DeltaTime;
			benchmarkValue += Mathf.FloorToInt(num);
			BenchMarkText_.text = benchmarkValue.ToString();
			BenchMarkFpsText_.text = defFpsText_ + "(fps:" + (int)num + ")";
			fpsCount++;
		}
	}

	public void SetBenchStar(int no)
	{
		BenchMarkFpsText_.text = defFpsText_;
		float num = benchmarkValue / fpsCount;
		if (num < 60f)
		{
			if ((bool)BenchMarkStar0_)
			{
				BenchMarkStar0_.SetActive(true);
			}
			if ((bool)BenchMarkStar1_)
			{
				BenchMarkStar1_.SetActive(false);
			}
			if ((bool)BenchMarkStar2_)
			{
				BenchMarkStar2_.SetActive(false);
			}
		}
		else if (num < 80f)
		{
			if ((bool)BenchMarkStar0_)
			{
				BenchMarkStar0_.SetActive(false);
			}
			if ((bool)BenchMarkStar1_)
			{
				BenchMarkStar1_.SetActive(true);
			}
			if ((bool)BenchMarkStar2_)
			{
				BenchMarkStar2_.SetActive(false);
			}
		}
		else
		{
			if ((bool)BenchMarkStar0_)
			{
				BenchMarkStar0_.SetActive(false);
			}
			if ((bool)BenchMarkStar1_)
			{
				BenchMarkStar1_.SetActive(false);
			}
			if ((bool)BenchMarkStar2_)
			{
				BenchMarkStar2_.SetActive(true);
			}
		}
	}
}
