using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class MoreThanPercentageRequirementType : IValueRequirementType
    {
        [SerializeField, Range(0, 1)]
        private float moreThan;

        [SerializeField]
        private bool triggerOnEqual;

        public bool RequirementMet(
            float value,
            float min,
            float max)
        {
            return this.triggerOnEqual
                ? Mathf.InverseLerp(min, max, value) >= moreThan
                : Mathf.InverseLerp(min, max, value) > moreThan;
        }
    }
}