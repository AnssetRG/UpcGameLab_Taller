using UnityEngine;

namespace Assets.Scripts.ExampleGame
{
    public class MusicManager : MonoBehaviour
    {
        [Header("Music Components")]
        [SerializeField] private AudioSource musicPlayer;
        [SerializeField] private AudioClip calmMusic;
        [SerializeField] private AudioClip dangerMusic;

        private static AudioSource _currentPlayer;
        private static AudioClip _calmMusic;
        private static AudioClip _dangerMusic;

        private void Awake()
        {
            _currentPlayer = musicPlayer;
            _calmMusic = calmMusic;
            _dangerMusic = dangerMusic;

            PlayCalmMusic();
        }

        public static void PlayCalmMusic()
        {
            _currentPlayer.clip = _calmMusic;
            _currentPlayer.Play();
        }

        public static void PlayDangerMusic()
        {
            _currentPlayer.clip = _dangerMusic;
            _currentPlayer.Play();
        }
    }
}