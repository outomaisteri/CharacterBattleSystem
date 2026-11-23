using UnityEngine;

using TMPro;
using UnityEngine.UI;

namespace Cthulhu
{
    public class SkillButton : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text nameLabel;

        [SerializeField]
        private Button button;

        private bool activatable = true;
        // TODO Show cooldown

        private SkillInstance skill;

        public event System.Action<SkillSO> OnSkillSelected;

        public void Init(SkillInstance skill, EncounterEventLog eventLog)
        {
            this.skill = skill;
            this.skill.ActivationStatusChanged += this.OnActivationStatusChanged;

            this.nameLabel.text = skill.SkillRef.DisplayName;

            eventLog.EventLogPlaybackStartedCallback += this.OnEventLogPlaybackStarted;
            eventLog.EventLogPlaybackEndedCallback += this.OnEventLogPlaybackEnded;

        }

        public void ExecuteSkill()
        {
            this.OnSkillSelected.Invoke(skill.SkillRef);
        }

        // TODO Disable timer for animations
        private void OnActivationStatusChanged(bool status)
        {
            this.activatable = status;
        }

        private void OnEventLogPlaybackStarted()
        {
            this.button.interactable = false;
        }

        private void OnEventLogPlaybackEnded()
        {
            this.button.interactable = this.activatable;
        }
    }
}