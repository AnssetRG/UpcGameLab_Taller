using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    public class PlayerAnimator : AnimatorController
    {

        [SerializeField] private string movementParameter;
        [SerializeField] private string damageParameter;
        [SerializeField] private string groundParameter;
        [SerializeField] private string jumpParameter;

        public void UpdateDamageAnimation(bool isDamaged)
        {
            animator.SetBool(damageParameter, isDamaged);
        }

        public void UpdateAnimations(float direction, float verticalSpeed, bool canJump)
        {
            spriteRenderer.flipX = direction < 0;

            animator.SetFloat(movementParameter, Mathf.Abs(direction));
            animator.SetBool(groundParameter, canJump);
            animator.SetFloat(jumpParameter, verticalSpeed);
        }
    }
}