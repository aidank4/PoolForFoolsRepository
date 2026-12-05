using UnityEngine;

public class MushroomBounce : MonoBehaviour
{
    [SerializeField] private AudioClip _bounceSFX;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "SolidBall" || collision.gameObject.tag == "StripedBall" || collision.gameObject.tag == "EightBall"
            || collision.gameObject.tag == "CueBall" || collision.gameObject.tag == "CueBallExtra")
        {
            SFXManager.Instance.PlaySFX(_bounceSFX, 1f, false, 0f); //Full volume, no loop, no delay
        }
    }
}
