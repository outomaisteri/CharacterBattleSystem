using System.Collections.Generic;
using UnityEngine;

using Cthulhu.Systems;
using Cthulhu.InventorySystem;

namespace Cthulhu
{
    public class PlayerController : PersistentSingleton<PlayerController>
	{
		[SerializeField]
		private BaseInventoryTemplateSO[] inventoryTemplates;

		private Inventory inventory;
		private List<HumanInstance> humanInstances =  new();
		private List<MonsterInstance> monsterInstances = new();

		public Inventory Inventory => this.inventory;

		public void Init(Inventory inventory)
		{
			this.inventory = inventory.IsEmpty
				? new Inventory(this.inventoryTemplates)
				: this.inventory = inventory;

			var humanItems = this.inventory.GetItems<RuntimeHumanItem>();
			foreach (var item in humanItems)
			{
				this.CreateHumanInstance(item);
			}
			var monsterItems = this.inventory.GetItems<RuntimeMonsterItem>();
			foreach (var item in monsterItems)
			{
				this.CreateMonsterInstance(item);
			}
		}

		public BaseRuntimeCharacterItem GetCharacterById(string characterId)
		{
			foreach (var human in this.humanInstances)
			{
				if (human.RuntimeCharacterItem.VariantId == characterId)
					return human.RuntimeCharacterItem;
			}
			foreach (var monster in this.monsterInstances)
			{
				if (monster.RuntimeCharacterItem.VariantId == characterId)
					return monster.RuntimeCharacterItem;
			}

			throw new System.ArgumentException($"No character found for ID '{characterId}'");
		}

		private void CreateHumanInstance(RuntimeHumanItem runtimeItem)
		{
			var characterInstance = new HumanInstance(runtimeItem);
			this.humanInstances.Add(characterInstance);
		}

		private void CreateMonsterInstance(RuntimeMonsterItem runtimeItem)
		{
			var characterInstance = new MonsterInstance(runtimeItem);
			this.monsterInstances.Add(characterInstance);
		}
	}
}