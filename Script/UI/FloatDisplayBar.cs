using UnityEngine;
using UnityEngine.UI;

using TMPro;

namespace Cthulhu
{
    public class FloatDisplayBar : MonoBehaviour
    {
        [SerializeField]
        private bool roundToInt = true;
        [SerializeField]
        private Image fillImage;
        [SerializeField]
        private TMP_Text valueLabel;
        [SerializeField]
        private string prefix;

        public void UpdateValue(float value, float max)
        {
            this.fillImage.fillAmount = value / max;
            
            var displayValue = this.roundToInt
                ? Mathf.CeilToInt(value)
                : value;
            
            this.valueLabel.text = string.Format($"{this.prefix}{displayValue.ToString()}");
        }
    }
}