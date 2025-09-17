using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int Life;
    public int Coin;

    public TextMeshProUGUI CoinText;

    public GameObject Life1;
    public GameObject Life2;
    public GameObject Life3;

    public GameObject GameOverPanel;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateLifeUI(Life);
        CoinText.text = "x " + Coin;
    }

    private void UpdateLifeUI(int life)
    {
        if (life <= 0)
        {
            GameOverPanel.SetActive(true);
            Time.timeScale = 0;

            Life1.SetActive(false);
            Life2.SetActive(false);
            Life3.SetActive(false);
            return;
        }
        Life1.SetActive(life >= 1);
        Life2.SetActive(life >= 2);
        Life3.SetActive(life >= 3);

    }

    public void RestartGame()
    {
        Application.LoadLevel(Application.loadedLevel);
    }
}