using Unity.VisualScripting;
using UnityEngine;

public class Coin : MonoBehaviour
{

    private AudioSource coinColect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coinColect = GameObject.Find("CoinColect").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            GameManager.score += 1;
            coinColect.Play();
        }
    }
}
