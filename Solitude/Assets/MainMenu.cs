using UnityEngine;
using UnityEngine.SceneManagement;

public partial class MainMenu : MonoBehaviour
{
#if UNITY_STANDALONE && !UNITY_EDITOR
    private static bool initialized;

    private void Awake()
    {
        if (initialized || Application.isBatchMode) return;
        initialized = true;
        SetDisplay(true);
    }

    private void Update() => CheckDisplayKey();

    public static void CheckDisplayKey()
    {
        if (Input.GetKeyDown(KeyCode.F11)) SetDisplay(!Screen.fullScreen);
    }

    private static void SetDisplay(bool fullscreen)
    {
        var desktop = Screen.currentResolution;
        if (!fullscreen)
        {
            Screen.SetResolution(desktop.width * 4 / 5, desktop.height * 4 / 5, FullScreenMode.Windowed);
            return;
        }
        if (Screen.fullScreenMode != FullScreenMode.FullScreenWindow ||
            Screen.width != desktop.width || Screen.height != desktop.height)
            Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
    }
#endif

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}
