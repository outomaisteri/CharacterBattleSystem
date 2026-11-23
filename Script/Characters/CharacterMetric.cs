using UnityEngine;

using MyBox;

namespace Cthulhu
{
	[System.Serializable]
	public class CharacterMetric
	{
		public delegate void MetricChangedDelegate(float value, float delta);
		public event MetricChangedDelegate OnMetricChangedCallback;

		[SerializeField]
		private CharacterMetricSO metricRef;

		[SerializeField]
		private float value;

		public float Value => this.value;
		public CharacterMetricSO MetricRef => this.metricRef;


		public void Increment(float delta)
		{
			this.value += delta;
			this.OnMetricChangedCallback?.Invoke(this.value, delta);
		}
	}
}
