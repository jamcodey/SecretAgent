using UnityEngine;

public class HUDMenu : MenuBase
{
    
    void Start()
    {
        menuType = MenuType.HUD;
    }
    public override void ShowMenu()
    {
        base.ShowMenu();
    }

    public override void HideMenu()
    {
        base.HideMenu();
    }

}
