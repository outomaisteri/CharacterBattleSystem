using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Cthulhu.InventorySystem
{
	[System.Serializable]
	public class Inventory
	{
		[SerializeField]
		private List<InventoryItem> inventoryItems = new();

		public Inventory()
			=> this.inventoryItems = new List<InventoryItem>();

		public Inventory(IInventoryTemplate[] templates)
		{
			this.inventoryItems = templates
				.Where(template => template != null)
				.SelectMany(template => template.GenerateInventory())
				.ToHashSet()
				.ToList();
		}
		
		public void SaveItems()
			=> this.inventoryItems
				.ForEach(item => item.SaveItem());

		public void LoadItems()
			=> this.inventoryItems
				.ForEach(item => item.LoadItem());

		public bool IsEmpty
			=> this.inventoryItems.Count == 0;

		public void CheckInventory()
		{
			foreach (var item in this.inventoryItems)
				Debug.Log($"Item type: {item.GetType()}");
		}

		public TItem GetItem<TItem>() where TItem : IItem
		{
			return this.inventoryItems
				.Select(inventoryItem => inventoryItem.Item)
				.OfType<TItem>()
				.FirstOrDefault(item => item != null);
		}

		public TItem[] GetItems<TItem>() where TItem : IItem
		{
			return this.inventoryItems
				.Select(inventoryItem => inventoryItem.Item)
				.OfType<TItem>()
				.Where(item => item != null)
				.ToArray();
		}
	}
}