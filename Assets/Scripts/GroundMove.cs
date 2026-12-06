using Unity.VisualScripting;
using UnityEngine;

public class GroundMove : MonoBehaviour
{
    public float speed = 2f;
    private float countMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (countMove <= 3) {
            transform.position += Vector3.right * speed * Time.deltaTime;
            countMove += Time.deltaTime;
        } else if (countMove <= 6)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            countMove += Time.deltaTime;
        } else
        {
            countMove = 0;
        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
