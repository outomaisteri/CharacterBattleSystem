using UnityEngine;

namespace Cthulhu.InventorySystem
{
	[System.Serializable]
	public class InventoryItem
	{
		[SerializeField]
		private BaseItemSO staticItemRef;
		[SerializeField]
		private string runtimeItemType;
		[SerializeField]
		private string runtimeItemJson;

		public int amount;

		public IItem Item { get; set; }

		public InventoryItem(IItem item, int amount)
		{
			this.Item = item;
			this.amount = amount;

			if (item is BaseItemSO)
				this.staticItemRef = (BaseItemSO)item;
			else
				this.SaveItem();
		}

		public void SaveItem()
		{
			if (this.Item is BaseItemSO)
				return;
			this.runtimeItemType = this.Item.GetType().AssemblyQualifiedName;
			this.runtimeItemJson = JsonUtility.ToJson(this.Item);
		}

		public void LoadItem()
		{
			this.Item = this.staticItemRef != null
				? this.staticItemRef
				: (IItem)JsonUtility.FromJson(this.runtimeItemJson, System.Type.GetType(this.runtimeItemType));
		}
	}
}