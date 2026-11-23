using System.Collections.Generic;
using Cthulhu.InventorySystem;
using UnityEngine;
using MEC;

namespace Cthulhu
{
    public class EncounterEventLog : MonoBehaviour
    {
        public interface IEncounterEvent
        {
            float Duration { get; }
        }

        public struct StatChangedEncounterEvent : IEncounterEvent
        {
            public float Duration => 0f;

            public CharacterStat.StatChangedInformation info;
        }

        public struct SkillActivatedEncounterEvent : IEncounterEvent
        {
            public float Duration => this.skillRef.AnimationDuration;

            public SkillSO skillRef;
        }

        public struct CurrencyChangedEncounterEvent : IEncounterEvent
        {
            public float Duration => 0f;

            public BaseCurrencyItem currencyRef;
            public float previousValue;
            public float newValue;
        }

        // --------------------------------------

        public delegate void EventLogPlaybackDelegate();

        public EventLogPlaybackDelegate EventLogPlaybackStartedCallback;
        public EventLogPlaybackDelegate EventLogPlaybackEndedCallback;
        public CharacterStat.StatChangedDelegate StatChangedPlaybackCallback;
        public SkillDriver.SkillExecutionDelegate SkillExecutedPlaybackCallback;

        public class EncounterEventGroup
        {
            public List<IEncounterEvent> events = new();
        }
    
        private EncounterController encounterController;
        private List<EncounterEventGroup> eventLog = new();
        private EncounterEventGroup currentEventGroup;

        public void Init(EncounterController encounterController)
        {
            this.encounterController = encounterController;
            
            foreach (var stat in this.encounterController.HumanCharacter.Stats)
            {
                stat.OnStatChangedCallback += this.OnOnStatChanged;
            }
            
            foreach (var stat in this.encounterController.MonsterCharacter.Stats)
            {
                stat.OnStatChangedCallback += this.OnOnStatChanged;
            }

            SkillDriver.Current.OnSkillStartedCallback += this.OnSkillStarted;
            SkillDriver.Current.OnSkillCompletedCallback += this.OnSkillCompleted;
        }

        // Change to OnDestroy? Need to stash all stats to unsubscribe
        public void Dispose()
        {
            foreach (var stat in this.encounterController.HumanCharacter.Stats)
            {
                stat.OnStatChangedCallback -= this.OnOnStatChanged;
            }
            
            foreach (var stat in this.encounterController.MonsterCharacter.Stats)
            {
                stat.OnStatChangedCallback -= this.OnOnStatChanged;
            }

            SkillDriver.Current.OnSkillStartedCallback -= this.OnSkillStarted;
            SkillDriver.Current.OnSkillCompletedCallback -= this.OnSkillCompleted;
        }

        private void OnOnStatChanged(CharacterStat.StatChangedInformation info)
        {
            this.currentEventGroup.events.Add(new StatChangedEncounterEvent
            {
                info = info
            });
        }

        public void OnSkillStarted(SkillSO skillRef)
        {
            this.currentEventGroup = new();
            this.currentEventGroup.events.Add(new SkillActivatedEncounterEvent
            {
                skillRef = skillRef
            });
        }

        public void OnSkillCompleted(SkillSO skillRef)
        {
            this.eventLog.Add(this.currentEventGroup);
            this.currentEventGroup = null;
        }

        public void PlaybackEvents()
        {
            // TODO Maybe add some safety checks and cancels here or something?
            Timing.RunCoroutine(this._PlaybackEvents());
        }

        private IEnumerator<float> _PlaybackEvents()
        {
            this.EventLogPlaybackStartedCallback?.Invoke();

            foreach (var group in this.eventLog)
            {
                foreach (var encounterEvent in group.events)
                {
                    switch (encounterEvent)
                    {
                        case StatChangedEncounterEvent statEvent:
                            this.StatChangedPlaybackCallback?.Invoke(statEvent.info);
                            break;
                        
                        case SkillActivatedEncounterEvent skillEvent:
                            this.SkillExecutedPlaybackCallback?.Invoke(skillEvent.skillRef);
                            break;
                    }
                    if (encounterEvent.Duration > 0f)
                        yield return Timing.WaitForSeconds(encounterEvent.Duration);
                }
            }

            this.eventLog.Clear();
            this.EventLogPlaybackEndedCallback?.Invoke();
        }
    }
}