using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class AreaController : MonoBehaviour
    {
        [SerializeField] private EnemyController enemyController;
        [SerializeField] private string playerTag;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log($"Collisioning with {collision.gameObject}");

            if (collision.CompareTag(playerTag))
            {
                Debug.Log("Calling when Collision with tag");

                enemyController.StartPersecution(collision.gameObject.transform);

                MusicManager.PlayDangerMusic();
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag(playerTag))
            {
                enemyController.StopPersecution();

                MusicManager.PlayCalmMusic();
            }
        }
    }
}