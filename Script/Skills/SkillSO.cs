using System.Collections.Generic;
using UnityEngine;

namespace Cthulhu
{
    [CreateAssetMenu]
    public class SkillSO : ScriptableObject, IItemVisualization
    {
        [System.Serializable]
        public class ActivationEffect
        {
		    [SerializeReference, SubclassSelector]
            public ISkillEffect skillEffects = null;
        }

        [SerializeField]
        private string displayName;

        [SerializeField]
        private SkillGroupSO skillGroup;

        [SerializeField]
        private List<ActivationEffect> actionvationEffects;

        [SerializeField, Range(0, 99)]
        private int cooldown; // TODO

        [SerializeField]
        private float animationDuration;

        public string DisplayName => this.displayName;
        public SkillGroupSO SkillGroup => this.skillGroup;
        public List<ActivationEffect> ActionvationEffects => this.actionvationEffects;
        public int Cooldown => this.cooldown;
        public float AnimationDuration => this.animationDuration;


        // Fix shared references when adding to list
        private void OnValidate()
        {
            if (actionvationEffects == null)
                return;

            HashSet<ISkillEffect> seenReferences = new HashSet<ISkillEffect>();

            for (int i = 0; i < actionvationEffects.Count; i++)
            {
                var entry = actionvationEffects[i];
                if (entry == null)
                    continue;

                if (!seenReferences.Add(entry.skillEffects))
                {
                    System.Type effectType = entry.skillEffects.GetType();
                    
                    string json = JsonUtility.ToJson(entry.skillEffects);

                    if (System.Activator.CreateInstance(effectType) is ISkillEffect newInstance)
                    {
                        JsonUtility.FromJsonOverwrite(json, newInstance);
                        entry.skillEffects = newInstance;
                    }
                }
            }
        }
    }
}