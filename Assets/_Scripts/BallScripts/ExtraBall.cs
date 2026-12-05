using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ExtraBall : MonoBehaviour
{
    //NOTE ExtraBall differs from ball by destroying the balls once stopped
    [Header("References")]
    private Player _poolCueScript;


    [Header("Audio")]
    [SerializeField] private AudioClip _hitSFX;


    [Header("Misc Variables")]
    private Rigidbody _ballRb;
    private float _minSpeed = 0.2f;
    private bool _canDestroy = false;

    //EVENTS
    public event Action BallsTouched;
    private void Start()
    {
        //ref
        _ballRb = GetComponent<Rigidbody>();

        StartCoroutine(MovementCheck());
    }

    public void Access(Player poolCueScript)
    {
        _poolCueScript = poolCueScript;

    }

    /// <summary>
    /// Runs infinitely at 0.5 second intervals.
    /// Checks if the extra ball is under a certain speed.
    /// If so it destroys the ball
    /// </summary>
    /// <returns></returns>
    IEnumerator MovementCheck()
    {
        if (!_poolCueScript.shootAvailable) //Can't destroy until player has shot
        {
            _canDestroy = true;
        }
        if (_ballRb.linearVelocity != Vector3.zero) // checks if ball is moving
        {
            if (_ballRb.linearVelocity.sqrMagnitude < _minSpeed && _canDestroy)
            {
                Destroy(this.gameObject);
            }
        }
        if (_ballRb.transform.position.y < -2f)
        {
            Destroy(this.gameObject);
        }

        //run infinitely like a slow update
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(MovementCheck());
    }


    /// <summary>
    /// If the extra ball hits a pocket the extra ball destroys unless player hasnt shot yet
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if ((other.gameObject.tag == "Pocket" || other.gameObject.tag == "EndPocket") && !_poolCueScript.shootAvailable)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "SolidBall" || collision.gameObject.tag == "StripedBall" || collision.gameObject.tag == "EightBall"
            || collision.gameObject.tag == "CueBall" || collision.gameObject.tag == "CueBallExtra")
        {
            BallsTouched?.Invoke(); //Event will cause other script to play sound
        }
    }
}
