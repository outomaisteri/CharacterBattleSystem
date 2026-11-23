using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class SkillStatEffect : ISkillEffect
    {
        [SerializeField]
		private CharacterItemSO targetCharacterRef;

		[SerializeField]
		private CharacterStatSO statRef;

		[SerializeField, SerializeReference, SubclassSelector]
		private BaseStatModifierType modifierType;

        [SerializeField]
        private bool required;

        public CharacterItemSO TargetCharacterRef => this.targetCharacterRef;
        public CharacterStatSO StatRef => this.statRef;
        public BaseStatModifierType ModifierType => this.modifierType;
        public bool Required => this.required;

        public void RunEffect()
        {
            GameManager.Current.PlayerState.GetCharacter(this.targetCharacterRef).ModifyStat(this.statRef, this.modifierType);
        }
    }
}