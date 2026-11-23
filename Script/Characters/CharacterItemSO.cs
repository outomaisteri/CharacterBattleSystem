using UnityEngine;

using Cthulhu.InventorySystem;

namespace Cthulhu
{
    public abstract class CharacterItemSO : BaseVariantItemSO
    {
        [SerializeField]
        private CharacterStat[] stats;
        [SerializeField]
        private CharacterMetric[] metrics;

        public CharacterStat[] Stats => this.stats;
        public CharacterMetric[] Metrics => this.metrics;
    }
}