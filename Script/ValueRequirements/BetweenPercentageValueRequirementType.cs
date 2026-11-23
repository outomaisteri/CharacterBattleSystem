using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class BetweenPercentageValueRequirementType : IValueRequirementType
    {
        [SerializeField]
        private float moreThan;

        [SerializeField]
        private float lessThan;

        [SerializeField]
        private bool triggerOnEqual;

        public bool RequirementMet(
            float value,
            float min,
            float max)
        {
            float percentage = Mathf.InverseLerp(min, max, value);
            return this.triggerOnEqual
                ? percentage >= moreThan && percentage <= lessThan
                : percentage > moreThan && percentage < lessThan;
        }
    }
}