using System.Collections.Generic;
using Cthulhu.Systems;
using UnityEngine;

namespace Cthulhu
{
    public class SkillDriver : PersistentSingleton<SkillDriver>
    {
		public delegate void SkillExecutionDelegate(
            SkillSO skillRef
        );
		public event SkillExecutionDelegate OnSkillStartedCallback;
		public event SkillExecutionDelegate OnSkillCompletedCallback;

		private Queue<SkillSO> skillQueue = new Queue<SkillSO>();

		public void EnqueueSkill(SkillSO skillRef)
		{
			this.skillQueue.Enqueue(skillRef);
			Debug.Log($"SKILL: Enqueue '{skillRef.DisplayName}'");

			if (this.skillQueue.Count == 1)
				this.ExecuteSkillEffects();
		}

        // TODO Apply to all characters of type?
		public void ExecuteSkillEffects()
		{
			while (this.skillQueue.Count > 0)
			{
				var skillRef = this.skillQueue.Peek();

				Debug.Log($"SKILL: Started '{skillRef.DisplayName}'");
				this.OnSkillStartedCallback?.Invoke(skillRef);

				foreach (var effect in skillRef.ActionvationEffects)
				{
					effect.skillEffects.RunEffect();
				}

				this.skillQueue.Dequeue();
				Debug.Log($"SKILL: Completed '{skillRef.DisplayName}'");
				this.OnSkillCompletedCallback?.Invoke(skillRef);
			}
		}
    }
}