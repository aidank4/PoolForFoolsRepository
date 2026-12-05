using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; } //Singleton

    [Header("References")]
    [SerializeField] private AudioSource _sfxGO;

    private bool _activeLoopSFX = false;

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
    public void PlaySFX(AudioClip audioClip, float volume, bool loop, float delay)
    {
        if (_activeLoopSFX) //destroy old looping sfx when this is called
        {
            Destroy(GameObject.Find("SFXGameObject(Clone)").gameObject);
            _activeLoopSFX = false;
        }

        AudioSource audioSource = Instantiate(_sfxGO, transform.position, Quaternion.identity); //spawn audio

        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.time = Mathf.Clamp(delay, 0.0f, audioClip.length - 0.01f);
        audioSource.Play(); //play audio


        if (!loop) //don't destroy looping sfx on timer
        {
            float duration = audioSource.clip.length;
            Destroy(audioSource.gameObject, duration); //destroy when finished
        }
        else
        {
            _activeLoopSFX = true;
        }

    }
}
