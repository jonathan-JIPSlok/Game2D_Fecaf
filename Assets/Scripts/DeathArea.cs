using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{

    private AudioSource deathSound;
    private bool killed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deathSound = GameObject.Find("DeathSound").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!deathSound.isPlaying && killed)
        {
            Destroy(GameObject.Find("HeartImage_" + GameManager.heartCount));
            GameManager.heartCount -- ;
            GameObject.Find("Player").transform.position = new Vector2(-8.49f, -3.54f);
            killed = false;
            Debug.Log(GameManager.heartCount);
            if (GameManager.heartCount == 0)
            {
                SceneManager.LoadScene("GameOver");
            }
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.tag == "Player") {
            killed = true;
            deathSound.Play();
            if (GameManager.maxCoins < GameManager.score)
            {
                GameManager.maxCoins = GameManager.score;
            }
        }
    }
}
