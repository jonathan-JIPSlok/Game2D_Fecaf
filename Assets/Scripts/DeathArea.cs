using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{

    private AudioSource deathSound;
    private bool killed;
    private int heartDestroy;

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
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            GameManager.score = 0;
            heartDestroy = GameManager.heartCount;
            Destroy(GameObject.Find("HeartImage_" + heartDestroy));
            GameManager.heartCount -- ;
            killed = false;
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
