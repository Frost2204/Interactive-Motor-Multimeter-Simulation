using UnityEngine;
using Utils;

namespace DefaultNamespace.Managers
{
    public class AudioManager : SingletonUtility<AudioManager>
    {
        #region Singleton
        #endregion

        #region Inspector Variables
        [SerializeField] private AudioClip beepClip;
        [SerializeField] private float beepVolume = 1f;
        #endregion

        #region Private Variables
        private AudioSource audioSource;
        #endregion

        #region Unity Methods
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
        #endregion

        #region Public Methods
        public void PlayBeep()
        {
            if (beepClip != null && audioSource != null)
            {
                audioSource.PlayOneShot(beepClip, beepVolume);
            }
        }

        public void PlayClip(AudioClip clip, float volume = 1f)
        {
            if (clip != null && audioSource != null)
            {
                audioSource.PlayOneShot(clip, volume);
            }
        }
        #endregion
    }
}