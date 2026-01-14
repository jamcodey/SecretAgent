using UnityEngine;

public abstract class MenuBase : MonoBehaviour
{
    public GameObject menu;

    public MenuType menuType;

    public virtual void ShowMenu()
    {
        menu.SetActive(true);
    }

    public virtual void HideMenu()
    {
        menu.SetActive(false);
    }
}

public enum MenuType
{
    HUD,
    GameOver,
    MissionComplete
}
