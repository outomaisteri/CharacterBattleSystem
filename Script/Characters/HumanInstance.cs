using Cthulhu.InventorySystem;
using UnityEngine;

namespace Cthulhu
{
    public class HumanInstance : BaseCharacterInstance<RuntimeHumanItem>
    {
        public HumanInstance(RuntimeHumanItem characterItem) : base(characterItem)
        {
        }
    }
}