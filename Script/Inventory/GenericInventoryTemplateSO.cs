using System.Collections.Generic;

using UnityEngine;

namespace Cthulhu.InventorySystem
{
    [CreateAssetMenu]
    public class GenericInventoryTemplateSO : BaseInventoryTemplateSO
	{
        [System.Serializable]
        public class ItemAddTemplate
        {
            public BaseItemSO itemRef;
            public int amount;
        }

        [SerializeField]
        private ItemAddTemplate[] itemTemplates;

        public override List<InventoryItem> GenerateInventory()
        {
            var items = new List<InventoryItem>();

            foreach (var item in this.itemTemplates)
            {
                items.Add(new InventoryItem(item.itemRef, item.amount));
            }

            return items;
        }
    }
}