using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public class SkillMetricEffect : ISkillEffect
    {
        [SerializeField]
        private CharacterItemSO targetCharacterRef;

        [SerializeField]
        private CharacterMetricSO metricRef;

        [SerializeField]
        private float increment;

        public void RunEffect()
        {
            GameManager.Current.PlayerState.GetCharacter(this.targetCharacterRef).IncrementMetric(this.metricRef, this.increment);
        }
    }
}