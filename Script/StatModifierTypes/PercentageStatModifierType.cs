using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class PercentageStatModifierType : BaseStatModifierType
    {
        [SerializeField, Range(-1, 1)]
		private float delta;
        
        public override bool CanAfford(CharacterStat stat)
        {
            if (delta > 0)
                return true;
            
            return stat.Value > (stat.Max - stat.Min) * (-delta);
        }
        
        public override float Calculate(CharacterStat stat)
        {
            float newValue = stat.Value + (stat.Max - stat.Min) * delta;

            if (stat.IsLimitBroken)
                return newValue;

            if (newValue > stat.Max)
                return stat.Max;

            if (newValue < stat.Min)
                return stat.Min;
            
            return newValue;
        }
    }
}