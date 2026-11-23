using UnityEngine;

namespace Cthulhu
{
	[System.Serializable]
	public class CharacterStatModifier
	{
		[SerializeField]
		private CharacterStatSO statRef;

		[SerializeField, SerializeReference, SubclassSelector]
		private BaseStatModifierType modifierRef; // TODO Rename

		public CharacterStatSO StatRef => this.statRef;
		public BaseStatModifierType Modifier => this.modifierRef;
	}
}