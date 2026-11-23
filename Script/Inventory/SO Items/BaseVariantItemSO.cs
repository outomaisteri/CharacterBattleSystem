using UnityEngine;

namespace Cthulhu.InventorySystem
{
	public abstract class BaseVariantItemSO : BaseItemSO, IVariantItem
	{
		protected string variantId;

		public string VariantId => this.variantId;
	}
}