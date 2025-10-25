using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioMixer audioMixer;
    public AudioSource BGMusicSource;
    public AudioSource UISFXSource;
    public AudioClip UIButtonClickSound;

    private float linearVolume;
    private float dBVolume;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        LoadAudioMixerValues();
    }

    public void LoadAudioMixerValues()
    {
        if (!PlayerPrefs.HasKey("MasterVolume") | !PlayerPrefs.HasKey("MusicVolume") | !PlayerPrefs.HasKey("SFXVolume"))
        {
            PlayerPrefs.SetFloat("MasterVolume", 0.5f);
            PlayerPrefs.SetFloat("MusicVolume", 0.5f);
            PlayerPrefs.SetFloat("SFXVolume", 0.5f);
            PlayerPrefs.Save();
        }

        audioMixer.SetFloat("MasterVolume", Mathf.Log10(PlayerPrefs.GetFloat("MasterVolume", 0.5f)) * 20);
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(PlayerPrefs.GetFloat("MusicVolume", 0.5f)) * 20);
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(PlayerPrefs.GetFloat("SFXVolume", 0.5f)) * 20);
    }

    public void MasterVolume(float value)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20);
    }

    public void MusicVolume(float value)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
    }

    public void SFXVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20);
    }

    public void UIClickSound()
    {
        UISFXSource.PlayOneShot(UIButtonClickSound);
    }

    public void StartBGMusic()
    {
        BGMusicSource.Play();
    }

    public void StopBGMusic()
    {
        BGMusicSource.Stop();
    }

    public void SaveAudioPrefs()
    {
        audioMixer.GetFloat("MasterVolume", out dBVolume);
        linearVolume = Mathf.Pow(10, dBVolume / 20);
        PlayerPrefs.SetFloat("MasterVolume", linearVolume);

        audioMixer.GetFloat("MusicVolume", out dBVolume);
        linearVolume = Mathf.Pow(10, dBVolume / 20);
        PlayerPrefs.SetFloat("MusicVolume", linearVolume);

        audioMixer.GetFloat("SFXVolume", out dBVolume);
        linearVolume = Mathf.Pow(10, dBVolume / 20);
        PlayerPrefs.SetFloat("SFXVolume", linearVolume);

        PlayerPrefs.Save();
    }
}
