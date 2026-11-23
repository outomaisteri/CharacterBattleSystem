using UnityEngine;
using UnityEngine.UI;

using TMPro;

using Cthulhu.InventorySystem;

namespace Cthulhu
{
    public class ManagementUIController : MonoBehaviour
    {
        // TODO Move to separate controller
        [SerializeField]
        private Button newGameButton;
        [SerializeField]
        private Button saveGameButton;
        [SerializeField]
        private Button loadGameButton;
        // TODO end
        
        [SerializeField]
        private Button startEncounterButton;

        [SerializeField]
        private TMP_Text SelectedHumanLabel;
        [SerializeField]
        private Transform humanListContainer;
        [SerializeField]
        private Button humanButtonPrefab;

        private GameManager gameManager;
        private RuntimeHumanItem SelectedHuman;

        public void Init(
            PlayerController playerController,
            ManagementController.SelectCharacter selecthumanDelegate)
        {
            this.gameManager = GameManager.Instance;

            var humans = playerController.Inventory.GetItems<RuntimeHumanItem>();
            foreach (var human in humans)
            {
                var buttonInstance = Instantiate(this.humanButtonPrefab, this.humanListContainer);
                // TODO Make button into small script for getting label
                var nameLabel = buttonInstance.transform.GetChild(0).GetComponent<TMP_Text>().text = human.CharacterName;
                buttonInstance.onClick.AddListener(() => selecthumanDelegate.Invoke(human));
                buttonInstance.onClick.AddListener(() => this.UpdateSelectedHuman(human));
            }

            this.SelectedHuman = this.gameManager.PlayerState.SelectedHuman;
            this.UpdateSelectedHuman(this.SelectedHuman);
        }

        public void NewGame()
        {
			this.gameManager.NewGame();
        }

        public void SaveGame()
        {
			this.gameManager.SaveGame(this.gameManager.CurrentSaveName);
        }

        public void LoadGame()
        {
			this.gameManager.LoadGame(this.gameManager.CurrentSaveName);
        }

        public void StartEncounter()
            => this.gameManager.StartEncounter();

        public void UpdateSelectedHuman(RuntimeHumanItem human)
        {
            this.SelectedHuman = human;
            this.SelectedHumanLabel.text = human != null
                ? human.CharacterName
                : "-";

            this.startEncounterButton.interactable = human != null;
        }
    }
}