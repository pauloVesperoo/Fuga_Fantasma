using UnityEngine;

namespace FugaFantasma
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Sons do Jogo")]
        [SerializeField] private AudioClip flapSound;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private AudioClip ambientSound;
        [SerializeField] private AudioClip collectSound;

        [Header("Configurações")]
        [SerializeField] [Range(0f, 1f)] private float flapVolume = 0.6f;
        [SerializeField] [Range(0f, 1f)] private float deathVolume = 0.8f;
        [SerializeField] [Range(0f, 1f)] private float ambientVolume = 0.3f;
        [SerializeField] [Range(0f, 1f)] private float collectVolume = 0.7f;

        private AudioSource flapSource;
        private AudioSource deathSource;
        private AudioSource ambientSource;
        private AudioSource collectSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            AudioSource[] sources = gameObject.GetComponents<AudioSource>();
            foreach (var s in sources) Destroy(s);

            flapSource = gameObject.AddComponent<AudioSource>();
            deathSource = gameObject.AddComponent<AudioSource>();
            ambientSource = gameObject.AddComponent<AudioSource>();

            flapSource.clip = flapSound;
            flapSource.volume = flapVolume;
            flapSource.playOnAwake = false;

            deathSource.clip = deathSound;
            deathSource.volume = deathVolume;
            deathSource.playOnAwake = false;

            ambientSource.clip = ambientSound;
            ambientSource.volume = ambientVolume;
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;

            collectSource = gameObject.AddComponent<AudioSource>();
            collectSource.clip = collectSound;
            collectSource.volume = collectVolume;
            collectSource.playOnAwake = false;
        }

        private void Start()
        {
            PlayAmbient();
        }

        public void PlayFlap()
        {
            if (flapSource != null && flapSource.clip != null)
                flapSource.Play();
        }

        public void PlayDeath()
        {
            if (deathSource != null && deathSource.clip != null)
                deathSource.Play();
        }

        public void PlayAmbient()
        {
            if (ambientSource != null && ambientSource.clip != null && !ambientSource.isPlaying)
                ambientSource.Play();
        }

        public void PlayCollect()
        {
            if (collectSource != null && collectSource.clip != null)
                collectSource.Play();
        }

        public void StopAmbient()
        {
            if (ambientSource != null)
                ambientSource.Stop();
        }
    }
}
