using UnityEngine;

using MyBox;

namespace Cthulhu
{
	[System.Serializable]
	public class CharacterStat
	{
		public struct StatChangedInformation
		{
			public string characterId;
			public float value;
			public float delta;
			public float min;
			public float max;
			public CharacterStatSO statRef;
		}

		public delegate void StatChangedDelegate(StatChangedInformation info);
		public event StatChangedDelegate OnStatChangedCallback;

		[SerializeField]
		private CharacterStatSO statRef;

		[SerializeField]
		private float value;

		[SerializeField]
		private float min;

		[SerializeField]
		private float max;

		[SerializeField]
		private CharacterStatLogic[] statLogic;

		private bool isLimitBroken;

		private string characterId;
		private string characterName; // For debug

		public CharacterStatSO StatRef => this.statRef;
		public float Value => this.value;
		public float Min => this.min;
		public float Max => this.max;
		public bool IsLimitBroken => this.isLimitBroken;

		public void Init(string characterId, string characterName)
		{
			this.characterId = characterId;
			this.characterName = characterName;
			this.statLogic
				.ForEach(logic => logic.Init(characterId, characterName, this));
		}

		public bool CanModifyStat(BaseStatModifierType modifierRef)
		{
			return modifierRef.CanAfford(this);
		}

		public void ModifyStat(BaseStatModifierType modifierRef)
		{
			float oldValue = this.value;
			this.value = modifierRef.Calculate(this);
			float delta = oldValue - this.value;
			Debug.Log($"STAT: Modified '{this.StatRef.DisplayName}' for character '{this.characterName}' to {this.value}");
			this.OnStatChangedCallback?.Invoke(new StatChangedInformation
			{
				characterId = this.characterId,
				value = this.value,
				delta = delta,
				min = this.min,
				max = this.max,
				statRef = this.statRef
			});
		}
	}
}
