using UnityEngine;

namespace Cthulhu
{
	[System.Serializable]
	public class PercentageCharacterStatLogicTrigger : BaseCharacterStatLogicTrigger
	{
		[SerializeField, Range(0, 1)]
		private float percentage;

        public override bool CheckTrigger(
			float value,
			float delta,
			float min,
			float max)
        {
			if (this.canTrigger == false)
            	return false;

			if (this.triggerMode == TriggerMode.Single)
				this.canTrigger = false;

			if (this.triggerValueMode == TriggerValueMode.Above &&
					this.GetPercentageValue(value, min, max) >= this.percentage)
				return true;
			
			if (this.triggerValueMode == TriggerValueMode.Below &&
					this.GetPercentageValue(value, min, max) <= this.percentage)
				return true;

			return false;
        }
	}
}