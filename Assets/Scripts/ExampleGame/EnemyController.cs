using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Movement Components")]
        [SerializeField] private Transform target;
        [SerializeField] private Transform enemy;
        [SerializeField] private Transform spawn;
        [SerializeField] private float speed = 5f;
        [SerializeField] private float minThreshold = 0.01f;

        [Header("Animation Components")]
        [SerializeField] private EnemyAnimator animatorController;

        private float _direction;

        private void Start()
        {
            target = spawn;
        }

        private void Update()
        {
            _direction = target.position.x - enemy.position.x;

            if (Mathf.Abs(_direction) < minThreshold)
            {
                _direction = 0f;
            }

            enemy.position += (Vector3.right * _direction).normalized * speed * Time.deltaTime;

            animatorController.UpdateAnimations(_direction);
        }

        public void StartPersecution(Transform newTarget)
        {
            target = newTarget;
        }

        public void StopPersecution()
        {
            target = spawn;
        }
    }
}