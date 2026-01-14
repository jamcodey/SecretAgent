using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }

    [SerializeField] private MenuBase[] menus;

    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SetMenu(MenuType.HUD);
    }
    public void SetMenu(MenuType menuType)
    {
        foreach (var menu in menus)
        {
            if (menu.menuType == menuType)
            {
                menu.ShowMenu();
            }
            else
            {
                menu.HideMenu();
            }
        }
    }
}
