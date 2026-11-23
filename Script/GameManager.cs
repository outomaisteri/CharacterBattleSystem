using UnityEngine.SceneManagement;

using Cthulhu.Systems;

namespace Cthulhu
{
    public class GameManager : PersistentSingleton<GameManager>
	{
		private const string MainSceneName = "Management";
		private const string EncounterSceneName = "Encounter";

		private SaveData saveData;

		private FileDataService dataService;
		private PlayerController playerController;
		private PlayerState playerState;

		public string CurrentSaveName
			=> this.saveData.Name;
		public PlayerState PlayerState
			=> this.playerState;

		protected override void Awake()
		{
			base.Awake();
			this.dataService = new FileDataService(new JsonSerializer());
		}

		private void Start()
		{
			this.playerController = PlayerController.Current;
			this.NewGame(true);
		}

		public void NewGame(bool loadScene = true)
		{
			this.playerState = new PlayerState();
			this.saveData = new SaveData
			{
				Name = "New Game",
				PlayerInventory = new InventorySystem.Inventory(),
			};
			this.playerController.Init(this.saveData.PlayerInventory);

			if (loadScene)
				this.StartManagement();
		}

		public void SaveGame(string saveName)
		{
			this.saveData.PlayerInventory = this.playerController.Inventory;
			this.saveData.PlayerInventory.SaveItems();
			this.dataService.Save(saveName, this.saveData);
		}

		public void LoadGame(string saveName)
		{
			this.playerState = new PlayerState();
			
			this.saveData = this.dataService.Load(saveName);
			this.saveData.PlayerInventory.LoadItems();
			this.playerController.Init(this.saveData.PlayerInventory);

			this.StartManagement();
		}

		public void DeleteGame(string saveName)
			=> this.dataService.Delete(saveName);
		
		public void StartEncounter()
			=> SceneManager.LoadScene(EncounterSceneName);
		
		public void StartManagement()
			=> SceneManager.LoadScene(MainSceneName);
	}
}