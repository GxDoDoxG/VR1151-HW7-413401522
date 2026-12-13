using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI moneyText, timerText;
    public GameObject gameOverText;
    public CoinManager factory;
    public float timeLimit = 60f;
    public AudioClip gameOverClip;

    int money;
    float timeLeft;
    bool isOver;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        timeLeft = timeLimit;
        gameOverText.SetActive(false);
    }

    void Update()
    {
        if (isOver) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) { timeLeft = 0f; GameOver(); }

        moneyText.text = $"Money: {money}";
        timerText.text = $"Time: {timeLeft:F1}";
    }

    public void AddMoney(int v)
    {
        if (!isOver) money += v;
    }

    void GameOver()
    {
        isOver = true;
        factory.enabled = false;
        gameOverText.SetActive(true);
        if (gameOverClip != null) audioSource.PlayOneShot(gameOverClip);
        Time.timeScale = 0f; // ±±¨îtime.deltaªº­¿²v!!!
    }
}