using Cthulhu.InventorySystem;

namespace Cthulhu
{
    public class BaseCharacterInstance<T> where T : BaseRuntimeCharacterItem
    {
        public T RuntimeCharacterItem { get; set; }

        protected BaseCharacterInstance(T characterItem)
        {
            this.RuntimeCharacterItem = characterItem;
        }
    }
}