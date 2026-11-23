using UnityEngine;

using Cthulhu.InventorySystem;

namespace Cthulhu
{
    // Funky workaround for generic inheritance - covariant vs invariant ¯\_(ツ)_/¯
    public abstract class BaseCharacterTemplateSO : ScriptableObject
    {
        public abstract BaseRuntimeCharacterItem BuildRuntimeCharacterItem();
    }

    public abstract class BaseCharacterTemplateSO<T> : BaseCharacterTemplateSO where T: CharacterItemSO
    {
        [SerializeField]
        protected T characterRef;
        [SerializeField]
        private CharacterStatModifier[] modifiers;
		[SerializeField]
		protected NameRepositorySO nameRepository;
    }
}