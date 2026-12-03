using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;


    //Functions to alter volume

    public void MasterSlider(float volume)
    {
        _audioMixer.SetFloat("Master", Mathf.Log10(volume) * 20f); //love the numbers
    }
    public void SFXSlider(float volume)
    {
        _audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20f); //love the numbers
    }
    public void MusicSlider(float volume)
    {
        _audioMixer.SetFloat("Music", Mathf.Log10(volume) * 20f); //love the numbers
    }
}
