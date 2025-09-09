using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.ExampleGame
{
    public class IconsLife : HealthManager
    {
        [SerializeField] private Image[] lifeFillers;

        private void Awake()
        {
            for (int i = 0; i < lifeFillers.Length; i++)
            {
                lifeFillers[i].color = Color.white;
            }
        }

        public override void DisplayLifeHud()
        {
            if (currentHP == maxHP) return;

            lifeFillers[currentHP].color = Color.black;
        }
    }
}