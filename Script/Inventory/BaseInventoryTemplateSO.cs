using System.Collections.Generic;
using UnityEngine;

namespace Cthulhu.InventorySystem
{
	public abstract class BaseInventoryTemplateSO : ScriptableObject, IInventoryTemplate
	{
		public abstract List<InventoryItem> GenerateInventory();
	}
}