using UnityEngine;

namespace Cthulhu.InventorySystem
{
	public class BaseItemSO : ScriptableObject, IItem
	{
#if UNITY_EDITOR
        [Multiline]
        public string DeveloperDescription = "";
#endif

		[SerializeField]
		private int maxAmount;

		public int MaxAmount => this.maxAmount;
	}
}