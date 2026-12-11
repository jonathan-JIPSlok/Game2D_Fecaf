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
    private bool notDistance;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        notDistance = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x - player.transform.position.x <= distance)
        {
            notDistance = false;
        }
        if (!notDistance)
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(GameObject.Find("HeartImage_" + GameManager.heartCount));
            GameManager.heartCount -- ;
            GameObject.Find("Player").transform.position = new Vector2(-8.49f, -3.54f);
            
        } else if (collision.name == "DeathArea")
        {
            Destroy(gameObject);
        }
    }
}
