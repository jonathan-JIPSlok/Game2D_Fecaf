using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static int score;
    public static int maxCoins;
    public static int heartCount;

    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI coinCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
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
        
    }
}
