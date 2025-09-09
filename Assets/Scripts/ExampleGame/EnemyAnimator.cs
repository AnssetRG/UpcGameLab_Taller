using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    public class EnemyAnimator : AnimatorController
    {
        [SerializeField] private string movementParameter;

        public void UpdateAnimations(float direction)
        {
            spriteRenderer.flipX = direction > 0;

            animator.SetFloat(movementParameter, Mathf.Abs(direction));
        }
    }
}