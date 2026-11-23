using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class SetPercentageStatModifierType : BaseStatModifierType
    {
        [SerializeField, Range(0, 1)]
		private float percentage;

        public override bool CanAfford(CharacterStat stat)
        {
            return true;
        }
        
        public override float Calculate(CharacterStat stat)
        {
            return Mathf.Lerp(stat.Min, stat.Max, percentage);
        }
    }
}