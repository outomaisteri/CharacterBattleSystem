using Cthulhu.InventorySystem;
using UnityEngine;

namespace Cthulhu
{
    public class MonsterInstance : BaseCharacterInstance<RuntimeMonsterItem>
    {
        public MonsterInstance(RuntimeMonsterItem characterItem) : base(characterItem)
        {
        }
    }
}