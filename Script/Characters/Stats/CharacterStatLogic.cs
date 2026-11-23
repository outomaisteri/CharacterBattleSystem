using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class CharacterStatLogic
    {
#if UNITY_EDITOR
        [Multiline]
        public string DeveloperDescription = "";
#endif

        [SerializeField, SerializeReference, SubclassSelector]
        private BaseCharacterStatLogicTrigger trigger;
        
        [SerializeField]
        private SkillSO[] activatedSkills;

        private string characterId;
        private string characterName; // For debug

        public void Init(
            string characterId,
            string characterName,
            CharacterStat stat)
        {
            this.characterId = characterId;
            this.characterName = characterName;
            stat.OnStatChangedCallback += this.OnStatChanged;
        }

        // TODO Implement IDisposable? Needed?
        public void Dispose(CharacterStat stat)
        {
            stat.OnStatChangedCallback -= this.OnStatChanged;
        }

		private void OnStatChanged(CharacterStat.StatChangedInformation info)
		{
			if (trigger.CheckTrigger(info.value, info.delta, info.min, info.max))
            {
                foreach (var skill in activatedSkills)
                {
                    SkillDriver.Current.EnqueueSkill(skill);
                }
            }
		}
    }
}
