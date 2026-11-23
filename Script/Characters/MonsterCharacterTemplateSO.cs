using UnityEngine;

using Cthulhu.InventorySystem;

namespace Cthulhu
{
	[CreateAssetMenu]
	public class MonsterCharacterTemplateSO : BaseCharacterTemplateSO<MonsterCharacterSO>
	{
		public override BaseRuntimeCharacterItem BuildRuntimeCharacterItem()
		{
			var randomName = this.nameRepository.GetRandomName(Random.value);
			return new RuntimeMonsterItem(this.characterRef, randomName);
		}
	}
}