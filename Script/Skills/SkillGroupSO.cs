using UnityEngine;

namespace Cthulhu
{
    [CreateAssetMenu]
    public class SkillGroupSO : ScriptableObject
    {
        [SerializeField]
        CharacterStatRequirements statRequirements;

        public bool RequirementsMet()
        {
            return this.statRequirements.RequirementsMet();
        }
    }
}