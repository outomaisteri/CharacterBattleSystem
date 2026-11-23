using UnityEngine;

using Cthulhu.InventorySystem;

namespace Cthulhu
{
    public class ManagementController : MonoBehaviour
    {
	    public delegate void SelectCharacter(BaseRuntimeCharacterItem character);
	    
        [SerializeField]
        private ManagementUIController managementUIController;
        
        private GameManager gameManager;

		private void Start()
		{
			var playerController = PlayerController.Current;
			if (playerController == null)
			{
				this.gameObject.SetActive(false);
				return;
			}
				
			this.gameManager = GameManager.Current;
			// TODO Lazy solution, need to think how to properly handle monster/monsters
			var monster = playerController.Inventory.GetItem<RuntimeMonsterItem>();
			this.gameManager.PlayerState.SelectedMonster = monster;
			this.managementUIController.Init(PlayerController.Current, SelectHuman);
		}

		private void SelectHuman(BaseRuntimeCharacterItem character)
		{
			var human = (RuntimeHumanItem)character;
			this.gameManager.PlayerState.SelectedHuman = human;
		}
	}
}