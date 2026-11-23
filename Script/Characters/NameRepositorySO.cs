using System.Linq;

using UnityEngine;

using MyBox;

namespace Cthulhu
{
	[CreateAssetMenu]
	public class NameRepositorySO : ScriptableObject
    {
        [System.Serializable]
        public class NameSegment
        {
            public float weight;
            public string[] names;

            public string GetRandomName()
                => this.names.GetRandom();
        }

        [SerializeField]
        private NameSegment[] nameSegments;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomWeight">0-1</param>
        /// <returns></returns>
        public string GetRandomName(float randomWeight)
        {
            var totalWeights = this.nameSegments
                .Sum(segment => segment.weight);
            randomWeight *= totalWeights;

            var runningWeight = 0f;
            foreach (var segment in this.nameSegments)
            {
                runningWeight += segment.weight;
                if (randomWeight < runningWeight)
                    return segment.GetRandomName();
            }

            Debug.LogError("Weighted random failed somehow");
            return "Dohn Joe";
        }
    }
}
