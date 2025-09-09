using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.ExampleGame
{
    public class BarLife : HealthManager
    {
        [SerializeField] private Slider lifeLSlider;

        private void Awake()
        {
            lifeLSlider.maxValue = maxHP;
            lifeLSlider.value = maxHP;
        }

        public override void DisplayLifeHud()
        {
            lifeLSlider.value = currentHP;
        }
    }
}