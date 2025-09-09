using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    public class AudioPlayer : MonoBehaviour
    {
        [Header("Audio Components")]
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioSource sfxPlayerWalk;
        [SerializeField] private AudioSource sfxPlayerJump;

        public void HandleWalkFoley(bool canJump, float direction)
        {
            if (canJump && direction != 0)
            {
                if (!sfxPlayerWalk.isPlaying)
                {
                    sfxPlayerWalk.Play();
                }
            }
            else
            {
                sfxPlayerWalk.Pause();
            }
        }

        public void PlayeJumpFoley()
        {
            sfxPlayerJump.PlayOneShot(jumpSound);
        }
    }
}