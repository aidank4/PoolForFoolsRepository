using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip _hitSFX;
    
    private Rigidbody _ballRb;
    private float _minSpeed = 0.2f;

    //EVENTS
    public event Action BallsTouched;

    private void Awake()
    {
        _ballRb = GetComponent<Rigidbody>();
        StartCoroutine(MovementCheck());
    }


    /// <summary>
    /// Runs infinitely at 0.5 second intervals.
    /// Checks if a ball is under a certain speed.
    /// If so it stops the ball
    /// </summary>
    /// <returns></returns>
    IEnumerator MovementCheck()
    {

        if (_ballRb.linearVelocity != Vector3.zero) // checks if ball is moving
        {
            if (_ballRb.linearVelocity.sqrMagnitude < _minSpeed)
            {
                // Stop the balls from moving and spinning manually so we aren't waiting on the physics system.
                _ballRb.linearVelocity = Vector3.zero;
                _ballRb.angularVelocity = Vector3.zero;
            }
        }
        //run infinitely like a slow update
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(MovementCheck());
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
