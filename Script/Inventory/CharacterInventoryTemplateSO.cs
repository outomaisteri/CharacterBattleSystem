using System.Collections.Generic;

using UnityEngine;

namespace Cthulhu.InventorySystem
{
    [CreateAssetMenu]
    public class CharacterInventoryTemplateSO : BaseInventoryTemplateSO
    {
        [System.Serializable]
        public class CharacterBuildOrder
		{
			public BaseCharacterTemplateSO template;
            public int amount;
		}

        [SerializeField]
        private CharacterBuildOrder[] characterBuildOrders;

        public override List<InventoryItem> GenerateInventory()
        {
            var items = new List<InventoryItem>();

            foreach (var order in this.characterBuildOrders)
            {
                for (var i = 0; i < order.amount; i++)
                {
                    var runtimeCharacter = order.template.BuildRuntimeCharacterItem();
                    items.Add(new InventoryItem(runtimeCharacter, 1));
                }
            }

            return items;
        }
    }
}