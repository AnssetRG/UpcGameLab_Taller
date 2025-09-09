using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    [RequireComponent(typeof(Animator))]
    public abstract class AnimatorController : MonoBehaviour
    {
        [Header("Animation Components")]
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] protected Animator animator;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
        }   
    }
}