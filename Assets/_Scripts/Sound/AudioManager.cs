using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Slider _musicSlider;

    [Header("SavedSettings")]
    private static float _masterVolume = 1.0f;
    private static float _sfxVolume = 1.0f;
    private static float _musicVolume = 1.0f;

    private void Awake()
    {
        //Initialize values with save
        _audioMixer.SetFloat("Master", Mathf.Log10(_masterVolume) * 20f);
        _masterSlider.value = _masterVolume;

        _audioMixer.SetFloat("SFX", Mathf.Log10(_sfxVolume) * 20f);
        _sfxSlider.value = _sfxVolume;

        _audioMixer.SetFloat("Music", Mathf.Log10(_musicVolume) * 20f);
        _musicSlider.value = _musicVolume;
    }

    public void MasterSlider(float volume)
    {
        _masterVolume = volume;
        _audioMixer.SetFloat("Master", Mathf.Log10(_masterVolume) * 20f);
    }
    public void SFXSlider(float volume)
    {
        _sfxVolume = volume;
        _audioMixer.SetFloat("SFX", Mathf.Log10(_sfxVolume) * 20f); 
    }
    public void MusicSlider(float volume)
    {
        _musicVolume = volume;
        _audioMixer.SetFloat("Music", Mathf.Log10(_musicVolume) * 20f); 
    }
}
