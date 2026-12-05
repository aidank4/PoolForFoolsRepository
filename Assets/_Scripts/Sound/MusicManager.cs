using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("Music Tracks")]
    [SerializeField] private AudioClip[] _musicClip;
    private AudioSource _audioSource;

    [Header("Menus")]
    [SerializeField] private GameObject _pause;
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _settings;
    

    private void Awake()
    {
        _audioSource = this.gameObject.GetComponent<AudioSource>();
        PlayGameSong();
    }


    /// <summary>
    /// Play the game song then queue next song
    /// </summary>
    private void PlayGameSong()
    {
        float duration;
        if (_musicClip.Length > 0) //Null check
        {
            _audioSource.clip = _musicClip[0]; //first index song - game song
            duration = _audioSource.clip.length;
            _audioSource.volume = 1f; //max volume
            _audioSource.Play();
            StartCoroutine(PlayNextSong(duration));
        }
        else
        {
            Debug.Log("NO SONG IN ARRAY");
        }
    }


    /// <summary>
    /// Play random track then queue next
    /// </summary>
    private void PlayRandomMusic()
    {
        int trackNum = Random.Range(0, _musicClip.Length); //Set as random track
        //if (trackNum > 0) trackNum = Random.Range(0, _musicClip.Length); //If not game track then repeat once to give higher odds of being game track

        float duration;
        Debug.Log("Selected Track: " + _musicClip[trackNum].name);
        _audioSource.clip = _musicClip[trackNum]; //randomSong
        duration = _audioSource.clip.length;
        _audioSource.volume = 1f; //max volume
        _audioSource.Play();
        StartCoroutine(PlayNextSong(duration));
    }

    /// <summary>
    /// Wait out a song duration then call play random music
    /// </summary>
    /// <param name="songDuration"></param>
    /// <returns></returns>
    private IEnumerator PlayNextSong(float songDuration)
    {
        yield return new WaitForSeconds(songDuration); //song ended
        PlayRandomMusic();

    }


    private void Update()
    {
        //Pause music in menus
        if (_pause.activeSelf == true || _mainMenu.activeSelf == true || _settings.activeSelf == true)
        {
            AudioListener.pause = true;
        }
        else
        {
            AudioListener.pause = false;
        }
    }
}
