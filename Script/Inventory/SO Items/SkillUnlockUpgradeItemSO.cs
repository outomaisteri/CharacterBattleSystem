using UnityEngine;

namespace Cthulhu.InventorySystem
{
    [CreateAssetMenu]
    public class SkillUnlockUpgradeItemSO : BaseUpgradeItemSO
    {
        [SerializeField]
        private SkillSO[] skillRefs;

        public SkillSO[] SkillRefs => this.skillRefs;
    }
}