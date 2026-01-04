using UnityEngine;

public class DisplayHandler : MonoBehaviour
{

    public void SetAppResolution(int width, int height, bool fullScreen)
    {
        Screen.SetResolution(width, height, fullScreen);
    }
    public void SetTo1080p()
    {
        // You can use Screen.fullScreen to maintain the current full-screen state
        SetAppResolution(1920, 1080, Screen.fullScreen);
    }

    public void SetTo720p()
    {
        SetAppResolution(1280, 720, Screen.fullScreen);
    }

    public void SetTo480()
    {
               SetAppResolution(640, 480, Screen.fullScreen);
    }
}
