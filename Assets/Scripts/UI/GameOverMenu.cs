using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MenuBase
{
    private void Start()
    {
        menuType = MenuType.GameOver;
    }
    public override void ShowMenu()
    {
        base.ShowMenu();
    }

    public override void HideMenu()
    {
        base.HideMenu();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
