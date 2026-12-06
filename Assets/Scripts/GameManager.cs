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
        heartCount = 3;
    }

    // Update is called once per frame
    void Update()
    {
        try {
            scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
            scoreText.text = score.ToString();
        } catch (NullReferenceException)
        {
            coinCount = GameObject.Find("CoinCount").GetComponent<TextMeshProUGUI>();
            coinCount.text =  maxCoins.ToString();
        }
        
    }
}
