using UnityEngine;

using Cthulhu.InventorySystem;

namespace Cthulhu
{
	[CreateAssetMenu]
	public class HumanCharacterTemplateSO : BaseCharacterTemplateSO<HumanCharacterSO>
	{
		public override BaseRuntimeCharacterItem BuildRuntimeCharacterItem()
		{
			var randomName = this.nameRepository.GetRandomName(Random.value);
			return new RuntimeHumanItem(this.characterRef, randomName);
		}
	}
}