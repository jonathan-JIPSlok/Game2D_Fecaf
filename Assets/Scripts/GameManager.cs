using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string MAX_COINS_KEY= "MaxCoins";

    public static int score;
    public static int maxCoins;
    public static int heartCount = 3;

    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI coinCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        maxCoins = PlayerPrefs.GetInt(MAX_COINS_KEY, 0);
    }

    // Update is called once per frame
    void Update()
    {
        GameObject scoreObject = GameObject.Find("ScoreText");
        if (scoreObject != null)
        {
            scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
            scoreText.text = score.ToString();
        }
        
        GameObject coinObject = GameObject.Find("CoinCount");
        if (coinObject)
        {
            coinCount = GameObject.Find("CoinCount").GetComponent<TextMeshProUGUI>();
            coinCount.text = maxCoins.ToString();
        }
        if (heartCount <= 0)
        {
            SceneManager.LoadScene("GameOver");
            heartCount = 3;
        }

        if (score > maxCoins)
        {
            PlayerPrefs.SetInt(MAX_COINS_KEY, score);
            maxCoins = score;
        }
        
    }
}
