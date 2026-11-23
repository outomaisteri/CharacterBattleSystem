using System.Linq;

using UnityEngine;

namespace Cthulhu.InventorySystem
{
	[System.Serializable]
	public class BaseRuntimeCharacterItem : IVariantItem
    {
        [SerializeField]
        private string variantId;

		[SerializeField]
		private CharacterItemSO characterRef;

		[SerializeField]
		private CharacterStat[] stats;

        [SerializeField]
        private CharacterMetric[] metrics;

		[SerializeField]
		private string characterName;

		public string VariantId => this.variantId;
        public CharacterItemSO CharacterRef => this.characterRef;
		public CharacterStat[] Stats => this.stats;
        public string CharacterName => this.characterName;
        public int MaxAmount => -1;

		public BaseRuntimeCharacterItem(
            CharacterItemSO character,
            string name)
        {
            this.variantId = System.Guid.NewGuid().ToString();
            this.characterRef = character;
            this.stats = ConstructInitialStats(character.Stats);
            this.metrics = ConstructInitialMetrics(character.Metrics);
            this.characterName = name;

            foreach (var stat in this.stats)
                stat.Init(this.variantId, this.characterName);

            static CharacterStat[] ConstructInitialStats(CharacterStat[] stats)
            {
                // Lazy "deep-copy" via json
                var copiedStats = new CharacterStat[stats.Length];
                for (var i = 0; i < stats.Length; i++)
                {
                    var jsonCopy = JsonUtility.ToJson(stats[i]);
                    copiedStats[i] = JsonUtility.FromJson<CharacterStat>(jsonCopy);
                }
                return copiedStats;
            }

            static CharacterMetric[] ConstructInitialMetrics(CharacterMetric[] metrics)
            {
                // Lazy "deep-copy" via json
                var copiedMetrics = new CharacterMetric[metrics.Length];
                for (var i = 0; i < metrics.Length; i++)
                {
                    var jsonCopy = JsonUtility.ToJson(metrics[i]);
                    copiedMetrics[i] = JsonUtility.FromJson<CharacterMetric>(jsonCopy);
                }
                return copiedMetrics;
            }
        }

        public bool CanModifyStat(CharacterStatSO statRef, BaseStatModifierType modifierRef)
        {
            var statToModify = this.GetStat(statRef);

            return statToModify.CanModifyStat(modifierRef);
        }

        public void ModifyStat(CharacterStatSO statRef, BaseStatModifierType modifierRef)
        {
            var statToModify = this.GetStat(statRef);

            statToModify.ModifyStat(modifierRef);
        }

        public void IncrementMetric(CharacterMetricSO metricRef, float delta)
        {
            var metricToIncrement = this.metrics
                .FirstOrDefault(metric => metric.MetricRef == metricRef);

            if (metricToIncrement == null)
            {
                Debug.LogWarning($"Metric '{metricRef.name}' not found for character {this.characterRef.name}");
                return;
            }

            metricToIncrement.Increment(delta);
        }

        public CharacterStat GetStat(CharacterStatSO statRef)
        {
            var matchingStat = this.stats
                .FirstOrDefault(stat => stat.StatRef == statRef);
            
            if (matchingStat == null)
                Debug.LogError($"No {statRef.DisplayName} found in character {this.characterName}");
            
            return matchingStat;
        }
    }
}