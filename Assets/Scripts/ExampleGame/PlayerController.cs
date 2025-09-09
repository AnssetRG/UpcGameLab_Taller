using System.Collections;
using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Input Strings")]
        [SerializeField] private string horizontalInput;
        [SerializeField] private string jumpInput;

        [Header("Movement Components")]
        [SerializeField] private Rigidbody2D rb2d;
        [SerializeField] private float horizontalSpeed;
        [SerializeField] private float jumpForce;
        [SerializeField] private string floorTag;
        [SerializeField] private string enemyTag;

        [Header("Audio Components")]
        [SerializeField] private AudioPlayer audioPlayer;

        [Header("Animation Component")]
        [SerializeField] private PlayerAnimator animatorController;

        [Header("Health Component")]
        [SerializeField] private HealthManager healthManager;

        private float _direction;
        private bool _canJump;
        private bool _jumpPressed;

        private void Awake()
        {
            if (rb2d == null)
            {
                rb2d = GetComponent<Rigidbody2D>();
            }

            if (!healthManager.gameObject.activeSelf)
            {
                healthManager.gameObject.SetActive(true);
            }
        }

        private void Start()
        {
            _canJump = false;
            _jumpPressed = false;
        }

        private void Update()
        {
            _direction = Input.GetAxisRaw(horizontalInput);

            if (Input.GetButtonDown(jumpInput) && _canJump)
            {
                _jumpPressed = true;
            }

            audioPlayer.HandleWalkFoley(_canJump, _direction);

            animatorController.UpdateAnimations(_direction, rb2d.velocity.y, _canJump);

            healthManager.DisplayLifeHud();
        }

        private void FixedUpdate()
        {
            rb2d.velocity = new Vector2(_direction * horizontalSpeed, rb2d.velocity.y);

            if (_jumpPressed && _canJump)
            {
                rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); //SCENARIO B
                _jumpPressed = false;
                _canJump = false;
                audioPlayer.PlayeJumpFoley();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag(floorTag))
            {
                _canJump = true;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag(floorTag))
            {
                _canJump = false;
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(enemyTag))
            {
                Debug.Log("Attacked by Enemy");
                animatorController.UpdateDamageAnimation(true);

                healthManager.HandleDamage();
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag(enemyTag))
            {
                animatorController.UpdateDamageAnimation(false);
            }
        }
    }
}