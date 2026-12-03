using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 100f;
    public AudioClip coinSound;

    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player1"))
        {
            AudioSource.PlayClipAtPoint(coinSound, transform.position);

            GameManager.instance.AddCoin(1);

            Destroy(gameObject);
        }

        if (other.CompareTag("Player2"))
        {
            AudioSource.PlayClipAtPoint(coinSound, transform.position);

            GameManager.instance.AddCoin(2);

            Destroy(gameObject);
        }
    }
}