using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace MenuSystems
{
    public class AudioSettings : MonoBehaviour
    {
        private static AudioSettings instance;

        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private AudioSource sound;

        private bool _loaded = false;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            LoadSettings();

            if (musicSlider != null)
                musicSlider.onValueChanged.AddListener(SetMusicVolume);

            if (sfxSlider != null)
                sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        public void SetMusicVolume(float volume)
        {
            float dbVolume = Mathf.Log10(volume) * 20;

            if (volume <= 0.001f) 
                dbVolume = -80f;

            audioMixer.SetFloat("MusicVolume", dbVolume);
            PlayerPrefs.SetFloat("MusicVolume", volume);
            PlaySound(volume);
        }

        public void SetSFXVolume(float volume)
        {
            float dbVolume = Mathf.Log10(volume) * 20;

            if (volume <= 0.001f)
                dbVolume = -80f;

            audioMixer.SetFloat("SFXVolume", dbVolume);
            PlayerPrefs.SetFloat("SFXVolume", volume);
            PlaySound(volume);
        }

        private void LoadSettings()
        {
           
            float savedMusicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
            float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume",1f);

            SetMusicVolume(savedMusicVolume);
            SetSFXVolume(savedSFXVolume);

            _loaded = true;

            if (musicSlider != null)
                musicSlider.value = savedMusicVolume;

            if (sfxSlider != null)
                sfxSlider.value = savedSFXVolume;
        }

        private void PlaySound(float volume)
        {
            if (!_loaded) return;
            sound.volume = volume;
            sound.Play();
        }
    }
}