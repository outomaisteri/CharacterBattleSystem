using System.Linq;
using UnityEngine;
using Cthulhu.InventorySystem;

namespace Cthulhu
{
	public class EncounterController : MonoBehaviour
	{
		public delegate void TurnIncrementedDelegate(int turnCount);
		public TurnIncrementedDelegate OnTurnIncrementedCallback;

		[SerializeField]
		private EncounterUIController uiController;

		[SerializeField]
		private EncounterEventLog encounterEventLog;
		
		[SerializeField]
		private SkillSO[] endEncounterSkills;

		private RuntimeHumanItem humanCharacter;
		private RuntimeMonsterItem monsterCharacter;
		private SkillInstance[] skills;
		private int turnCount;

		public EncounterEventLog EncounterEventLog => this.encounterEventLog;
		public RuntimeHumanItem HumanCharacter => this.humanCharacter;
		public RuntimeMonsterItem MonsterCharacter => this.monsterCharacter;
		public SkillInstance[] Skills => this.skills;
		public int TurnCount => this.turnCount;

		private void Start()
		{
			var gameManager = GameManager.Current;
			var playerController = PlayerController.Current;

			this.humanCharacter = gameManager.PlayerState.SelectedHuman;
			Debug.Assert(this.humanCharacter != null);
			this.monsterCharacter = gameManager.PlayerState.SelectedMonster;
			Debug.Assert(this.monsterCharacter != null);
			
			var skillUnlockItems = playerController.Inventory.GetItems<SkillUnlockUpgradeItemSO>();
			this.skills = skillUnlockItems
				.SelectMany(item => item.SkillRefs)
				.Select(item => new SkillInstance(item))
				.ToArray();
			this.turnCount = 0;

			this.uiController.Init(this);
			this.uiController.OnSkillSelected += this.HandleSkillSelected;

			this.encounterEventLog.Init(this);
			this.encounterEventLog.EventLogPlaybackEndedCallback += OnEventLogPlaybackEnded;

			this.RefreshSkills();
		}

		public void EndEncounter()
		{
			foreach (var skillRef in endEncounterSkills)
			{
				SkillDriver.Current.EnqueueSkill(skillRef);
			}
			this.encounterEventLog.Dispose();
            GameManager.Current.StartManagement();
		}

		private void OnEventLogPlaybackEnded()
		{
			this.OnTurnIncrementedCallback(this.turnCount);
		}

		private void RefreshSkills()
		{
			foreach (var skill in this.skills)
			{
				skill.RefreshActivationStatus();
			}
		}

		private void HandleSkillSelected(SkillSO skillRef)
		{
			SkillDriver.Current.EnqueueSkill(skillRef);
			this.RefreshSkills();
			this.turnCount++;
			this.encounterEventLog.PlaybackEvents();
		}
	}
}
