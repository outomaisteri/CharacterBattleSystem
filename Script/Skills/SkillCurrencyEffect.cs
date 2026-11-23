using Cthulhu.InventorySystem;
using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class SkillCurrencyEffect : ISkillEffect
    {
        [SerializeField]
		private BaseCurrencyItem currencyRef;

		[SerializeField, SerializeReference, SubclassSelector]
		private BaseStatModifierType modifierType;

        public void RunEffect()
        {
            // TODO
        }
    }
}