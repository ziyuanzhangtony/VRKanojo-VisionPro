using System.Collections;
using UnityEngine;

namespace UIWidgetsSamples.Tasks
{
	public class TaskTests : MonoBehaviour
	{
		public TaskView Tasks;

		public void AddTask()
		{
			Task task = new Task();
			task.Name = "Random Task";
			task.Progress = 0;
			Task task2 = task;
			Tasks.DataSource.Add(task2);
			StartCoroutine(UpdateProgress(task2, 1f, Random.Range(1, 10)));
		}

		private IEnumerator UpdateProgress(Task task, float time, int delta)
		{
			while (task.Progress < 100)
			{
				yield return new WaitForSeconds(time);
				task.Progress = Mathf.Min(task.Progress + delta, 100);
			}
		}
	}
}
