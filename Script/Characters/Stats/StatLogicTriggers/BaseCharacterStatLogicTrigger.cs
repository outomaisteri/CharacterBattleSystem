using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
	public abstract class BaseCharacterStatLogicTrigger
	{
		// TODO flat vs percentage
		// value
		// trigger mode - single, "always" (when past threshold, need better name) - can be bool?
		public enum TriggerMode
		{
			Single = 0,
			Repeated = 1
		}

		public enum TriggerValueMode
		{
			Above = 0,
			Below = 1
		}

		[SerializeField]
		protected TriggerMode triggerMode;

		[SerializeField]
		protected TriggerValueMode triggerValueMode;

		protected bool canTrigger = true;

		// TODO Trigger reset for Single
		// IE Once per "encounter" or such

		public abstract bool CheckTrigger(
			float value,
			float delta,
			float min,
			float max);

		protected float GetPercentageValue(
			float value,
			float min,
			float max)
		{
			return Mathf.InverseLerp(min, max, value);
		}
	}
}