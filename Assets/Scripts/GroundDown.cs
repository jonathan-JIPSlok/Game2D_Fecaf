using Unity.VisualScripting;
using UnityEngine;

public class GroundDown : MonoBehaviour
{

    public float speedDown = 4f;
    public float sleepTime = 0.5f;

    private bool playerCollider;

    private float timeCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCollider = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerCollider)
        {
            timeCount += Time.deltaTime;
        }
        if (timeCount > sleepTime)
        {
            transform.position += Vector3.down * speedDown * Time.deltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerCollider = true;
        } else if (collision.gameObject.name == "DeathArea")
        {
            Destroy(gameObject);
        }
    }
}
