using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UImanager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textScore;
    [SerializeField] private TextMeshProUGUI textBestScore;
    private void Start()
    {
        GameOver.Instance.OnGameEnded += UpdateScores; 
    }
    private void UpdateScores(bool value)
    {
        int currentScore = GameManager.Instance.currentScore;

        int bestScore = PlayerPrefsManager.Instance.LoadInt("BestScore");

        if (currentScore > bestScore)
        {
            PlayerPrefsManager.Instance.SaveInt("BestScore", currentScore);
            bestScore = currentScore;
        }

        textScore.text = "Score: " + currentScore.ToString();
        textBestScore.text = "Best Score: " + bestScore.ToString();
    }

    public void RestartScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
