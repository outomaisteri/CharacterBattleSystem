using UnityEngine;

namespace Cthulhu
{
	[CreateAssetMenu]
	public class CharacterStatSO : ScriptableObject, IItemVisualization
	{
		[SerializeField]
		private string displayName;
		
		public string DisplayName => this.displayName;
	}
}