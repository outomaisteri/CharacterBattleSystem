using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Cthulhu
{
    public class EncounterUIController : MonoBehaviour
    {
        [Header("Skills")]
        [SerializeField]
        private SkillButton skillButtonPrefab;
        [SerializeField]
        private GridLayoutGroup skillLayout;

        [Header("Stats")]
        [SerializeField]
        private StatValueDisplayer statBarPrefab;
        [SerializeField]
        private HorizontalLayoutGroup humanStatLayout;
        [SerializeField]
        private CharacterStatSO[] humanStatsToVisualize;
        [SerializeField]
        private HorizontalLayoutGroup monsterStatLayout;
        [SerializeField]
        private CharacterStatSO[] monsterStatsToVisualize;

        [Header("Other")]
        [SerializeField]
        private TMP_Text turnCountLabel;
        private Button endEncounterButton;

        private EncounterController encounterController;

        public event System.Action<SkillSO> OnSkillSelected;

        public void Init(EncounterController encounterController)
        {
            this.encounterController = encounterController;

            foreach (var stat in this.encounterController.HumanCharacter.Stats)
            {
                if (this.humanStatsToVisualize.Contains(stat.StatRef) == false)
                    continue;
                var statBar = Instantiate(this.statBarPrefab, this.humanStatLayout.transform);
                statBar.Init(stat, this.encounterController.HumanCharacter.VariantId, this.encounterController.EncounterEventLog);
            }
            
            foreach (var stat in this.encounterController.MonsterCharacter.Stats)
            {
                if (this.monsterStatsToVisualize.Contains(stat.StatRef) == false)
                    continue;
                var statBar = Instantiate(this.statBarPrefab, this.monsterStatLayout.transform);
                statBar.Init(stat, this.encounterController.MonsterCharacter.VariantId, this.encounterController.EncounterEventLog);
            }

            foreach (var skill in this.encounterController.Skills)
            {
                var skillButton = Instantiate(this.skillButtonPrefab, this.skillLayout.transform);
                skillButton.Init(skill, this.encounterController.EncounterEventLog);
                skillButton.OnSkillSelected += this.HandleSkillSelected;
            }

            encounterController.OnTurnIncrementedCallback += this.OnTurnIncremented;
            this.OnTurnIncremented(0);
        }

        public void EndEncounter()
        {
            // TODO Need to disable button during animations OR cancel coroutine
            this.encounterController.EndEncounter();
        }

        private void HandleSkillSelected(SkillSO skillRef)
        {
            this.OnSkillSelected.Invoke(skillRef);
        }

        private void OnTurnIncremented(int turnCount)
        {
            this.turnCountLabel.SetText("Turn {0}", turnCount);
        }
    }
}