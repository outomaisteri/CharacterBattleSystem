using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class CharacterStatRequirement
    {
        [SerializeField]
		private CharacterItemSO targetCharacterRef;

		[SerializeField]
		private CharacterStatSO statRef;

        [SerializeField, SerializeReference, SubclassSelector]
        private IValueRequirementType requirementType;

        // TODO Limit break

        public bool RequirementMet()
        {
            var stat = GameManager.Current.PlayerState.GetCharacter(this.targetCharacterRef).GetStat(this.statRef);
            return this.requirementType.RequirementMet(stat.Value, stat.Min, stat.Max);
        }
    }
}