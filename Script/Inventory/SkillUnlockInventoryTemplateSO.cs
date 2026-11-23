using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Cthulhu.InventorySystem
{
    [CreateAssetMenu]
    public class SkillUnlockInventoryTemplateSO : BaseInventoryTemplateSO
    {
        [System.Serializable]
        public class SkillUnlockOrder
		{
			public SkillUnlockUpgradeItemSO skillUnlock;
		}

        [SerializeField]
        private SkillUnlockOrder[] skilllUnlockOrders;

        public override List<InventoryItem> GenerateInventory()
			=> this.skilllUnlockOrders
                .Select(order => new InventoryItem(order.skillUnlock, 1))
                .ToList();
    }
}