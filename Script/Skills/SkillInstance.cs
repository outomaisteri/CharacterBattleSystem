

using System.Linq;

namespace Cthulhu
{
    public class SkillInstance
    {
        public event System.Action<bool> ActivationStatusChanged;

        private SkillSO skillRef;
        private int cooldown;
        private bool activatable;

        public SkillSO SkillRef => this.skillRef;
        public bool Activatable => this.activatable;

        public SkillInstance(SkillSO skillRef)
        {
            this.skillRef = skillRef;
            this.cooldown = this.skillRef.Cooldown;
            this.activatable = true;
        }

        public void DecrementCooldown()
        {
            this.cooldown--;
        }

        public void RefreshActivationStatus()
        {
             bool newStatus =
                this.cooldown <= 0 &&
                this.skillRef.SkillGroup.RequirementsMet() &&
                this.RequirementsMet();

            if (this.activatable == newStatus)
                return;

            this.activatable = newStatus;
            ActivationStatusChanged?.Invoke(this.activatable);
        }

        private bool RequirementsMet()
        {
            var statEffects = this.skillRef.ActionvationEffects
                .Select(activationEffect => (ISkillEffect)activationEffect.skillEffects)
                .OfType<SkillStatEffect>()
                .ToList();

            foreach (var effect in statEffects)
            {
                if (effect.Required)
                {
                    var character = GameManager.Current.PlayerState.GetCharacter(effect.TargetCharacterRef);
                    if (character.CanModifyStat(effect.StatRef, effect.ModifierType) == false)
                        return false;
                }
            }

            return true;
        }
    }
}