using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    public abstract class HealthManager : MonoBehaviour
    {
        [Header("Health Components")]
        [SerializeField] protected int maxHP = 10;
        [SerializeField] protected int currentHP = 10;
        
        public abstract void DisplayLifeHud();

        public virtual void HandleDamage(int damage = 1)
        {
            currentHP--;

            currentHP = Mathf.Clamp(currentHP, 0, 10);
        }
    }
}