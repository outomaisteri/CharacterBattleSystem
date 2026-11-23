using System.Collections.Generic;

namespace Cthulhu
{
    public interface IValueRequirementType
    {
        public abstract bool RequirementMet(
            float value,
            float min,
            float max
        );
    }
}