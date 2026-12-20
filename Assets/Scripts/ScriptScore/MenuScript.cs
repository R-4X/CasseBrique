using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    #region Methods
    public void OpenSelectedLevel()  //string nameLevel
    {
        string currentSceneName = "LevelTuto";
        SceneManager.LoadScene(currentSceneName);
    }

    public void OpenControlLevel()
    {
        string currentSceneName = "ControlMenu";
        SceneManager.LoadScene(currentSceneName);
    }

    public void OpenSelectionLevel()
    {
        GameManager.Instance.ResetGame(); 
        string currentSceneName = "SelectLevelMenu";
        SceneManager.LoadScene(currentSceneName);
    }

    public void OpenMainMenu()
    {
        GameManager.Instance.ResetGame();
        string currentSceneName ="MainMenu";
        SceneManager.LoadScene(currentSceneName);
    }

    public void OpenExternalLink(string url)
    {
        Application.OpenURL(url);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    #endregion Methods
}
