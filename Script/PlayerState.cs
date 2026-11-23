using Cthulhu.InventorySystem;
using UnityEngine;

namespace Cthulhu
{
    public class PlayerState
    {
        public RuntimeHumanItem SelectedHuman { get; set; }
        public RuntimeMonsterItem SelectedMonster { get; set; }

        public BaseRuntimeCharacterItem GetCharacter(CharacterItemSO characterRef)
        {
            switch (characterRef)
            {
                case HumanCharacterSO:
                    return GameManager.Current.PlayerState.SelectedHuman;
                case MonsterCharacterSO:
                    return GameManager.Current.PlayerState.SelectedMonster;
                default:
                    Debug.LogError($"Unsupported character reference {characterRef.name}");
                    return null;
            }
        }
    }
}