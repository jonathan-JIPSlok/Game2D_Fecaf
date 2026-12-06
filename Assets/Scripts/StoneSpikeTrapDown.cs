using System;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class StoneSpikeTrapDown : MonoBehaviour
{
    public float speed = 6f;
    public float distance = 1.7f;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Vector2.Distance(player.transform.position, transform.position) <= 2f)
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }*/
        if (transform.position.x - player.transform.position.x <= distance)
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        } else if (collision.name == "DeathArea")
        {
            Destroy(gameObject);
        }
    }
}
