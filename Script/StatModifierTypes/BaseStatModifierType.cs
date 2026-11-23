using UnityEngine;

namespace Cthulhu
{
    [System.Serializable]
    public abstract class BaseStatModifierType
    {
        // Should this take direct variables instead to limit scope?
        // TODO Add modifier list from items etc
        public abstract bool CanAfford(CharacterStat stat);

        public abstract float Calculate(CharacterStat stat);
    }
}