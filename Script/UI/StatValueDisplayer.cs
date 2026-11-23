using UnityEngine;

using TMPro;

namespace Cthulhu
{
    public class StatValueDisplayer : MonoBehaviour
    {
        [SerializeField]
        private FloatDisplayBar displayBar;
        
        [SerializeField]
        private TMP_Text statNameLabel;

        private CharacterStatSO statRef;
        private string characterId;

        public void Init(
            CharacterStat stat,
            string characterId,
            EncounterEventLog eventLog)
        {
            this.statRef = stat.StatRef;
            this.characterId = characterId;

            eventLog.StatChangedPlaybackCallback += this.OnStatChanged;
            this.OnStatChanged(new CharacterStat.StatChangedInformation 
            {
                characterId = characterId,
                value = stat.Value,
                delta = 0,
                min = stat.Min,
                max = stat.Max,
                statRef = stat.StatRef
            });
            this.statNameLabel.text = string.Format($"<rotate=-90>{stat.StatRef.DisplayName}"); // TODO Don't hardcode
        }

        private void OnStatChanged(CharacterStat.StatChangedInformation info)
        {
            if (info.statRef != this.statRef || info.characterId != this.characterId)
                return;
            
            this.displayBar.UpdateValue(info.value, info.max);
        }
    }
}
