
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private GameObject GameOverPanel;

    private void Awake()
    {
        GameOverPanel.SetActive(false);
    }

    private void Update()
    {
        SetScoreText();
        if (GameManager.instance.IsOver())
        {
            GameOverPanel.SetActive(true);
            return;
        }
    }


    private void SetScoreText()
    {
        scoreUI.SetText(GameManager.instance.GetScore().ToString());

    }

    public void RePlay()
    {
        SceneManager.LoadScene(1);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }


}
