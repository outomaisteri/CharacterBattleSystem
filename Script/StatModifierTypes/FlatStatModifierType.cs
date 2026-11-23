using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class FlatStatModifierType : BaseStatModifierType
    {
        [SerializeField]
		private float delta;

        public override bool CanAfford(CharacterStat stat)
        {
            if (delta > 0)
                return true;
            
            return stat.Value > Mathf.Abs(delta);
        }

        public override float Calculate(CharacterStat stat)
        {
            float newValue = stat.Value + delta;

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