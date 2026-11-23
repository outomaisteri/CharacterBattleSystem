using System.Collections.Generic;

namespace Cthulhu.InventorySystem
{
	// TODO Change into abstract base class? Does this need to be an interface?
    public interface IInventoryTemplate
    {
		List<InventoryItem> GenerateInventory();
	}
}