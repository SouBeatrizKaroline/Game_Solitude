using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Keep screen choices across scene changes, without keeping the menu Canvas alive.
public sealed class SolitudeDisplay : MonoBehaviour
{
    private static SolitudeDisplay instance;
    private Image artwork, backdrop;
    private TMP_Text victory;
    private bool ending;
    private string journey;

    public static void FinishJourney(int hearts, float light)
    {
        Install();
        instance.journey = "Corações recolhidos · " + hearts + "     Luz restante · " + Mathf.CeilToInt(light);
    }
    private Rect lastSafe;
    private Vector2Int lastSize;

    public static void Install()
    {
        if (instance) return;
        instance = new GameObject("Solitude Display").AddComponent<SolitudeDisplay>();
        DontDestroyOnLoad(instance.gameObject);
        SceneManager.sceneLoaded += instance.Bind;
        instance.Bind(SceneManager.GetActiveScene(), LoadSceneMode.Single);
#if UNITY_STANDALONE && !UNITY_EDITOR
        if (!Application.isBatchMode) SetDisplay(true);
#endif
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= Bind;
        if (instance == this) instance = null;
    }

    private void Bind(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive || (artwork && artwork.gameObject.scene == scene)) return;
        ending = scene.name == "final";
        if (!ending) journey = null;
        artwork = backdrop = null;
        victory = null;
        if (!ending && scene.name != "Menu") return;
        foreach (var root in scene.GetRootGameObjects())
        {
            var canvas = root.GetComponent<Canvas>();
            if (!canvas) continue;
            if (ending)
            {
                artwork = canvas.GetComponentInChildren<Image>();
                victory = canvas.GetComponentInChildren<TMP_Text>();
            }
            else
            {
                var button = canvas.GetComponentInChildren<MainMenu>();
                if (button) artwork = button.GetComponent<Image>();
            }
            if (artwork) break;
        }
        Layout();
    }

    private static void SizeImage(Image image, Vector2 size)
    {
        var rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
    }

    private void Layout()
    {
        lastSize = new Vector2Int(Screen.width, Screen.height);
        lastSafe = Screen.safeArea;
        if (lastSize.x < 1 || lastSize.y < 1 || lastSafe.width < 1 || lastSafe.height < 1) return;
        if (artwork && artwork.sprite)
        {
            Vector2 original = artwork.sprite.rect.size;
            float sx = lastSize.x / original.x, sy = lastSize.y / original.y;
            float fill = Mathf.Max(sx, sy), fit = Mathf.Min(sx, sy);
            // The title and prompt are baked into the menu illustration.
            bool protectTitle = !ending && fill > fit * 1.08f;
            if (protectTitle && !backdrop)
            {
                var layer = new GameObject("Ambiente", typeof(RectTransform), typeof(Image));
                layer.transform.SetParent(artwork.transform.parent, false);
                layer.transform.SetAsFirstSibling();
                backdrop = layer.GetComponent<Image>();
                backdrop.sprite = artwork.sprite;
                backdrop.raycastTarget = false;
                backdrop.color = new Color(.24f, .20f, .32f);
            }
            if (backdrop)
            {
                backdrop.enabled = protectTitle;
                if (protectTitle) SizeImage(backdrop, original * fill);
            }
            SizeImage(artwork, original * (protectTitle ? fit : fill));
        }
        if (!victory) return;
        var text = victory.rectTransform;
        text.anchorMin = new Vector2((lastSafe.xMin + lastSafe.width * .05f) / lastSize.x,
            (lastSafe.yMax - lastSafe.height * .20f) / lastSize.y);
        text.anchorMax = new Vector2((lastSafe.xMax - lastSafe.width * .05f) / lastSize.x,
            (lastSafe.yMax - lastSafe.height * .02f) / lastSize.y);
        text.offsetMin = text.offsetMax = Vector2.zero;
        victory.enableAutoSizing = true;
        victory.fontSizeMin = 12;
        victory.fontSizeMax = Mathf.Max(12f, lastSafe.height * .125f);
        victory.alignment = TextAlignmentOptions.Center;
        victory.raycastTarget = false;
    }

    private void Update()
    {
#if UNITY_STANDALONE && !UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F11)) SetDisplay(!Screen.fullScreen);
#endif
        if ((artwork || victory) && (lastSize.x != Screen.width || lastSize.y != Screen.height ||
            lastSafe != Screen.safeArea)) Layout();
        if (!ending) return;
        if (Input.GetKeyDown(KeyCode.R)) LeaveEnding("SampleScene");
        else if (Input.GetKeyDown(KeyCode.Escape)) LeaveEnding("Menu");
    }

    private void LeaveEnding(string scene)
    {
        if (!ending) return;
        ending = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    private void OnGUI()
    {
        if (!ending) return;
        Rect safe = Screen.safeArea;
        float scale = Mathf.Min(safe.height / 230f, Mathf.Min(safe.width / 340f, Mathf.Max(1f, safe.height / 600f)));
        if (scale <= 0f) return;
        var previous = GUI.matrix;
        var tint = GUI.backgroundColor;
        GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x, Screen.height - safe.yMin, 0),
            Quaternion.identity, Vector3.one * scale);
        if (!string.IsNullOrEmpty(journey)) GUI.Box(new Rect(-157, -103, 314, 32), journey);
        GUI.backgroundColor = new Color(.69f, .58f, .85f);
        if (GUI.Button(new Rect(-157, -67, 151, 48), "Jogar de novo")) LeaveEnding("SampleScene");
        if (GUI.Button(new Rect(6, -67, 151, 48), "Voltar ao menu")) LeaveEnding("Menu");
        GUI.backgroundColor = tint;
        GUI.matrix = previous;
    }

#if UNITY_STANDALONE && !UNITY_EDITOR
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
}
