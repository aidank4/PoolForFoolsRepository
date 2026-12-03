using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; } //Singleton

    [Header("References")]
    [SerializeField] private AudioSource _sfxGO;

    private void Awake() //Singleton
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        else
        {
            Instance = this;
        }
    }


    /// <summary>
    /// Spawn play and destroy an audio clip
    /// </summary>
    /// <param name="audioClip"></param>
    /// <param name="volume"></param>
    public void PlaySFX(AudioClip audioClip, float volume)
    {
        AudioSource audioSource = Instantiate(_sfxGO, transform.position, Quaternion.identity); //spawn audio

        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play(); //play audio

        float duration = audioSource.clip.length;
        Destroy(audioSource, duration); //destroy when finished
    }
}
