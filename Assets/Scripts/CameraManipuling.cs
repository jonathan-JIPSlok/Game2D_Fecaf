using UnityEngine;

public class CameraManipuling : MonoBehaviour
{
    public float MinPositionX = 0f;

    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.x > transform.position.x ||
            player.transform.position.x < transform.position.x &&
            transform.position.x > MinPositionX)

        {
            transform.position = new Vector3(player.transform.position.x, 0, -10);
        }
        if (transform.position.x < MinPositionX)
        {
            transform.position = new Vector3(MinPositionX, 0, -10);
        }
    }
}
