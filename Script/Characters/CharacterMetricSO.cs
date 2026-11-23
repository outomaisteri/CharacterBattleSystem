using UnityEngine;

namespace Cthulhu
{
	[CreateAssetMenu]
	public class CharacterMetricSO : ScriptableObject, IItemVisualization
	{
		[SerializeField]
		private string displayName;

		[SerializeField]
		private string displaySuffix;

		[SerializeField]
		private bool displayAsInt;
		
		public string DisplayName => this.displayName;
		public string DisplaySuffix => this.displaySuffix;
		public bool DisplayAsInt => this.displayAsInt;
	}
}