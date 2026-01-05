using UnityEngine;
using UnityEngine.UI;

public enum SettingMenu
{
    Display,
    Audio,
    Controls,
    ToMainMenu
}
public class UISettings : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject Display;
    [SerializeField] private GameObject Audio;
    [SerializeField] private GameObject Controls;
    [SerializeField] private GameObject MainMenu;
    [SerializeField] private GameObject SettingsCanvas;

    [Header("Buttons")]
    [SerializeField] private Button DisplayBtn;
    [SerializeField] private Button AudioBtn;
    [SerializeField] private Button ControlsBtn;
    [SerializeField] private Button ExitBtn;

    private SettingMenu currentMenu = SettingMenu.Display;

    private void Start()
    {
        // IMPORTANT: use lambda, not direct call
        DisplayBtn.onClick.AddListener(() => OnStateChange(SettingMenu.Display));
        AudioBtn.onClick.AddListener(() => OnStateChange(SettingMenu.Audio));
        ExitBtn.onClick.AddListener(() => OnStateChange(SettingMenu.ToMainMenu));
        ControlsBtn.onClick.AddListener(() => OnStateChange(SettingMenu.Controls));

        // Ensure correct menu on start
/*        OnStateChange(SettingMenu.Display);
*/    }

    private void OnStateChange(SettingMenu state)
    {
        currentMenu = state;

        // Disable all menus first
        Display.SetActive(false);
        MainMenu.SetActive(false);
        Audio.SetActive(false);
        Controls.SetActive(false);  


        switch (state)
        {
            case SettingMenu.Display:
                Display.SetActive(true);
                MainMenu.SetActive(false);
                Audio.SetActive(false);
                Controls.SetActive(false); ;
                break;

            case SettingMenu.ToMainMenu:
                MainMenu.SetActive(true);
                Display.SetActive(false);
                Audio.SetActive(false);
                Controls.SetActive(false);
                SettingsCanvas.SetActive(false);

                break;

            case SettingMenu.Audio:
                MainMenu.SetActive(false);
                Display.SetActive(false);
                Audio.SetActive(true);
                Controls.SetActive(false); ;
                break;

            case SettingMenu.Controls:
                MainMenu.SetActive(false);
                Display.SetActive(false);
                Audio.SetActive(false);
                Controls.SetActive(true); 
                break;
        }
    }

}
