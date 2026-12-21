using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public string targetScene = "GameScene";
    public Button PlayButton;
    public Button QuitButton;

    void Start()
    {
        PlayButton.onClick.AddListener(PlaySelectedScene);
        QuitButton.onClick.AddListener(QuitGame);
    }

    public void PlaySelectedScene()
    {
        SceneManager.LoadScene(targetScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}