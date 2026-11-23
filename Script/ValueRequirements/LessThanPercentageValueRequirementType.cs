using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class LessThanPercentageRequirementType : IValueRequirementType
    {
        [SerializeField, Range(0, 1)]
        private float lessThan;

        [SerializeField]
        private bool triggerOnEqual;

        public bool RequirementMet(
            float value,
            float min,
            float max)
        {
            return this.triggerOnEqual
                ? Mathf.InverseLerp(min, max, value) <= lessThan
                : Mathf.InverseLerp(min, max, value) < lessThan;
        }
    }
}