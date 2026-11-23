

namespace Cthulhu.InventorySystem
{
	[System.Serializable]
	public class RuntimeHumanItem : BaseRuntimeCharacterItem
	{
		public RuntimeHumanItem(HumanCharacterSO character, string name) : base(character, name)
		{
		}
	}
}