using UnityEngine;

public class CameraManipuling : MonoBehaviour
{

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
            transform.position.x > 0)

        {
            transform.position = new Vector3(player.transform.position.x, 0, -10);
        }
        if (transform.position.x < 0)
        {
            transform.position = new Vector3(-0.04f, 0, -10);
        }
    }
}
