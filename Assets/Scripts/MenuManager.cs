using UnityEngine;
using UnityEngine.SceneManagement;

public class InitButton : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Iniciar()
    {
        GameManager.heartCount = 3;
        GameManager.score = 0;
        SceneManager.LoadScene("Level 1");
    }

}
