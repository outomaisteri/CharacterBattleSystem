using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Cthulhu.InventorySystem
{
    [CreateAssetMenu]
    public class CurrencyInventoryTemplateSO : BaseInventoryTemplateSO
    {
        [System.Serializable]
        public class CurrencyOrder
		{
			public BaseCurrencyItem currency;
            public int amount;
		}

        [SerializeField]
        private CurrencyOrder[] currencyOrders;

        public override List<InventoryItem> GenerateInventory()
			=> this.currencyOrders
                .Select(order => new InventoryItem(order.currency, order.amount))
                .ToList();
    }
}