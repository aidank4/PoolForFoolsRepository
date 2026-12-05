using System.Collections;
using UnityEngine;

public class BallsHitSoundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _ballManagerRef;
    private BallManager _ballManager;
    [SerializeField] private GameObject _poolCueRef;
    private Player _poolCue;
    [SerializeField] private GameObject _cueBall;

    [Header("Audio")]
    [SerializeField] private AudioClip _hitSFX;

    private int _hitCounter = 0;
    private bool _spawnDone = false; //Keep reference to if the balls just spawned or if they are past spawn and can move

    private void Awake()
    {
        _ballManager = _ballManagerRef.GetComponent<BallManager>();
        _poolCue = _poolCueRef.GetComponent<Player>();

        //Get CueBall ball script to detect collision event
        Ball ballScript = _cueBall.GetComponent<Ball>();
        if (ballScript != null)
        {
            ballScript.BallsTouched += HandleBallsTouched;
        }
        else
        {
            Debug.Log("Ball Script Null: ERROR");
        }
        StartCoroutine(WaitForBallSpawn());
    }

    private void OnEnable()
    {
        _ballManager.BallSpawned += HandleBallSpawned;
        _poolCue.BallSpawned += HandleExtraBallSpawned;

    }
    private void OnDisable()
    {
        _ballManager.BallSpawned -= HandleBallSpawned;
        _poolCue.BallSpawned -= HandleExtraBallSpawned;
    }

    private void HandleBallSpawned(GameObject ball)
    {
        //Get spawned ball ball scripts to handle collision event
        Ball ballScript = ball.GetComponent<Ball>();
        if (ballScript != null)
        {
            ballScript.BallsTouched += HandleBallsTouched;
        }
        else
        {
            Debug.Log("Ball Script Null: ERROR");
        }
    }


    private void HandleExtraBallSpawned(GameObject ball)
    {
        //Get spawned ball ball scripts to handle collision event
        ExtraBall ballScript = ball.GetComponent<ExtraBall>();
        if (ballScript != null)
        {
            ballScript.BallsTouched += HandleBallsTouched;
        }
        else
        {
            Debug.Log("Ball Script Null: ERROR");
        }
    }

    private void HandleBallsTouched()
    {
        if (_spawnDone == true) //Dont start making noise until balls are settled
        {
            _hitCounter++;
            if (_hitCounter > 0 &&  _hitCounter % 2 == 0)
            {
                SFXManager.Instance.PlaySFX(_hitSFX, 0.2f, false, 0.1f); //0.2 volume, no loop, 0.1 second delay
                _hitCounter -= 2;
            }
        }
    }

    private IEnumerator WaitForBallSpawn()
    {
        yield return new WaitForSeconds(0.5f);
        _spawnDone = true;
    }
}
