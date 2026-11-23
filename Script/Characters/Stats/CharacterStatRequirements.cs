using System.Collections.Generic;

namespace Cthulhu
{
    [System.Serializable]
    public class CharacterStatRequirements
    {
        public List<CharacterStatRequirement>  statRequirements;
        
        public bool RequirementsMet()
        {
            foreach (var requirement in statRequirements)
            {
                if (requirement.RequirementMet() == false)
                    return false;
            }
            return true;
        }
    }
}