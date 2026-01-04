using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public enum Menus
{
    SETTINGS,
    MAINMENU,
    STARTGAME,
    EXIT
}

public class UIHandlerIso : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject MainMenu;
    [SerializeField] private GameObject Settings;

    [Header("Buttons")]
    [SerializeField] private Button Start_Button;
    [SerializeField] private Button Quit_Button;
    [SerializeField] private Button Settings_Button;

    private Menus currentMenu = Menus.MAINMENU;

    private void Start()
    {
        // IMPORTANT: use lambda, not direct call
        Start_Button.onClick.AddListener(() => OnStateChange(Menus.STARTGAME));
        Settings_Button.onClick.AddListener(() => OnStateChange(Menus.SETTINGS));
        Quit_Button.onClick.AddListener(() => OnStateChange(Menus.EXIT));

        // Ensure correct menu on start
        OnStateChange(Menus.MAINMENU);
    }

    private void OnStateChange(Menus state)
    {
        currentMenu = state;

        // Disable all menus first
        MainMenu.SetActive(false);
        Settings.SetActive(false);

        switch (state)
        {
            case Menus.MAINMENU:
                MainMenu.SetActive(true);
                Settings.SetActive(false);
                break;

            case Menus.SETTINGS:
                MainMenu.SetActive(false);
                Settings.SetActive(true);
                break;

            case Menus.STARTGAME:
                StartGame();
                break;

            case Menus.EXIT:
                QuitGame();
                break;
        }
    }

    public void StartGame()
    {
        Debug.Log("Starting Game...");
        // Example:
        SceneManager.LoadScene("IsoShooter");
    }

    private void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

}