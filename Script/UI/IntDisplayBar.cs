using UnityEngine;
using UnityEngine.UI;

using TMPro;

namespace Cthulhu
{
    public class IntDisplayBar : MonoBehaviour
    {
        [SerializeField]
        private Image fillImage;
        [SerializeField]
        private TMP_Text valueLabel;

        public void UpdateValue(int value, int max)
        {
            this.fillImage.fillAmount = (float)value / max;
            this.valueLabel.SetText("{0}", value);
        }
    }
}