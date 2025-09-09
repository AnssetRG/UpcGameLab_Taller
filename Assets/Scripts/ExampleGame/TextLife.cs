using TMPro;
using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    public class TextLife : HealthManager 
    {
        [SerializeField] private TMP_Text lifeText;

        public override void DisplayLifeHud()
        {
            lifeText.text = $"Life: {currentHP:00}";
        }
    }
}