using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LightSystem : MonoBehaviour
{
    public Light lampada;
    public float intencidade;
    public float totalTime;
    public float currentTime;
    public Slider barra;
#if SOLITUDE_PREVIEW
    [System.NonSerialized]
#endif
    [Min(1f)] public float maxTime = 30f;
#if SOLITUDE_PREVIEW
    [System.NonSerialized]
#endif
    [Min(0f)] public float heartRecovery = 10f;
    public bool IsGameOver { get; private set; }
    private bool paused;
    private const string PaceKey = "solitude.gentle";
    internal bool GentlePace { get; set; }

    internal void TogglePace()
    {
        if (!paused && !IsGameOver) return;
        GentlePace = !GentlePace;
        PlayerPrefs.SetInt(PaceKey, GentlePace ? 1 : 0);
        PlayerPrefs.Save();
    }
    private int hearts;
    public int Hearts { get { return hearts; } }
    public float Protection { get; private set; }
    private float messageUntil;
    private float baseIntensity, pulseAge = PulseDuration, pulseStrength;
    private const float PulseDuration = .85f;
    private Color baseTint, pulseTint, gaugeTint;
    private UnityEngine.UI.Graphic gauge;
    private bool lit;

    // One soft envelope per interaction. Never stack brightness or change the playable range.
    private void Pulse(Color tint, float strength)
    {
        pulseAge = 0f;
        pulseTint = tint;
        pulseStrength = strength;
    }

    internal float PulseWeight
    {
        get
        {
            if (pulseAge >= PulseDuration) return 0f;
            float wave = Mathf.Sin(Mathf.PI * pulseAge / PulseDuration);
            return wave * wave;
        }
    }

    internal void AnimateLamp(float seconds)
    {
        if (paused || IsGameOver || !lit || seconds <= 0f || pulseAge >= PulseDuration) return;
        pulseAge = Mathf.Min(PulseDuration, pulseAge + seconds);
        float weight = PulseWeight;
        if (lampada != null)
        {
            lampada.intensity = baseIntensity * (1f + weight * pulseStrength);
            lampada.color = Color.Lerp(baseTint, pulseTint, weight * .32f);
        }
        if (gauge != null)
        {
            Color tint = pulseTint;
            tint.a = gaugeTint.a;
            gauge.color = Color.Lerp(gaugeTint, tint, weight * .55f);
        }
    }

    private void RestLight()
    {
        if (!lit) return;
        pulseAge = PulseDuration;
        if (lampada != null) { lampada.intensity = baseIntensity; lampada.color = baseTint; }
        if (gauge != null) gauge.color = gaugeTint;
    }
    private string message;
    private const float ProtectionLimit = 5f;
    private Rect lastSafe;
    private int lastHeight;

    private static float HudScale(Rect safe)
    {
        float fit = Mathf.Min(safe.width / 360f, safe.height / 315f);
        return Mathf.Min(fit, Mathf.Max(1f, Mathf.Min(safe.width, safe.height) / 480f));
    }

    private void FitBar()
    {
        if (!barra) return;
        Rect safe = Screen.safeArea;
        if (lastSafe == safe && lastHeight == Screen.height) return;
        lastSafe = safe;
        lastHeight = Screen.height;
        float scale = HudScale(safe);
        var rect = (RectTransform)barra.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(safe.xMin + 10f * scale, safe.yMax - Screen.height - 58f * scale);
        rect.sizeDelta = new Vector2(Mathf.Min(290f * scale, safe.width - 110f * scale), 28f * scale);
        barra.interactable = false;
    }

    void Start()
    {
        Time.timeScale = 1f;
        GentlePace = PlayerPrefs.GetInt(PaceKey, 0) == 1;
        maxTime = Mathf.Max(1f, maxTime);
        if (lampada != null) { baseIntensity = lampada.intensity; baseTint = lampada.color; }
        if (barra && barra.fillRect) gauge = barra.fillRect.GetComponent<UnityEngine.UI.Graphic>();
        if (gauge != null) gaugeTint = gauge.color;
        lit = true;
        if (barra != null) { barra.minValue = 0f; barra.maxValue = maxTime; }
        FitBar();
        Refresh();
    }

    void Update()
    {
        FitBar();
        if (Input.GetKeyDown(KeyCode.Escape) && !IsGameOver) SetPaused(!paused);
        if (Input.GetKeyDown(KeyCode.R) && (paused || IsGameOver)) Restart();
        AdvanceLight(Time.deltaTime);
        AnimateLamp(Time.deltaTime);
    }

    // The quieter pace does not slow jumps, enemies or the invulnerability interval.
    internal void AdvanceLight(float elapsed)
    {
        if (paused || IsGameOver || !(elapsed > 0f) || float.IsInfinity(elapsed)) return;
        totalTime -= elapsed * (GentlePace ? .5f : 1f);
        Refresh();
    }

    public void TakeDamage(float amount)
    {
        if (paused || IsGameOver) return;
        if (!(amount > 0f) || float.IsInfinity(amount)) return;
        float absorbed = Mathf.Min(Protection, amount);
        Protection -= absorbed;
        totalTime -= amount - absorbed;
        if (absorbed >= amount) Pulse(new Color(.57f, .84f, 1f), .10f);
        else Pulse(new Color(.98f, .56f, .49f), -.09f);
        Feedback(absorbed >= amount ? "Sua luz protegeu você" :
            absorbed > 0f ? "A proteção suavizou o impacto" : "Procure um coração para se recuperar");
        Refresh();
    }

    void Refresh()
    {
        totalTime = Mathf.Clamp(totalTime, 0f, maxTime);
        currentTime = intencidade = totalTime;
        if (lampada != null) lampada.range = intencidade;
        if (barra != null) barra.value = currentTime;
        if (totalTime <= 0f)
        {
            RestLight();
            IsGameOver = true;
            Time.timeScale = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (paused || IsGameOver || !other.CompareTag("Heart") || !other.gameObject.activeSelf) return;
        // Destroy is deferred; disable now to prevent duplicate collection.
        other.gameObject.SetActive(false);
        Destroy(other.gameObject);
        RecoverHeart();
    }

    private void RecoverHeart()
    {
        if (paused || IsGameOver) return;
        hearts++;
        float recovered = Mathf.Max(0f, heartRecovery);
        bool wasFull = totalTime >= maxTime;
        float surplus = Mathf.Max(0f, recovered - (maxTime - totalTime));
        float previous = Protection;
        Protection = Mathf.Min(ProtectionLimit, Protection + surplus);
        totalTime += recovered;
        Pulse(new Color(1f, .82f, .56f), .16f);
        Feedback(Protection > previous ? "Luz extra virou proteção" :
            wasFull ? "Coração guardado" : "Sua luz se fortaleceu");
        Refresh();
    }

    private void Feedback(string value)
    {
        message = value;
        messageUntil = Time.time + 1.5f;
    }

    private string Hint()
    {
        if (Time.time < messageUntil) return message;
        if (totalTime <= 5f) return "Pouca luz · procure um coração";
        if (Protection > 0f) return "Proteção contra impacto · " + Mathf.CeilToInt(Protection) + " / 5";
        return Input.touchSupported ? "Use as setas e Pular" : "A/D ou setas para mover · Espaço para pular";
    }

    void SetPaused(bool value)
    {
        if (value)
        {
            var motor = GetComponent<PlayerMovement>();
            if (motor != null) motor.ClearInput();
        }
        paused = value;
        Time.timeScale = value ? 0f : 1f;
    }
    void OnApplicationFocus(bool focused) { if (!focused && !IsGameOver) SetPaused(true); }
    void OnApplicationPause(bool background) { if (background && !IsGameOver) SetPaused(true); }
    void OnDisable() { RestLight(); Time.timeScale = 1f; }
    void Restart() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }

    void OnGUI()
    {
        Rect safe = Screen.safeArea;
        float scale = HudScale(safe);
        if (scale <= 0f) return;
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(safe.xMin, Screen.height - safe.yMax, 0),
            Quaternion.identity, Vector3.one * scale);
        float width = safe.width / scale;
        float height = safe.height / scale;
        if (!paused && !IsGameOver)
        {
            string status = (GentlePace ? "Luz · ½ ritmo  " : "Autoestima: ") + Mathf.CeilToInt(totalTime) + " / " + maxTime + "   |   Corações: " + hearts;
            GUI.Box(new Rect(10, 10, Mathf.Min(290, width - 110), 48),
                status + "\n" + Hint());
            if (GUI.Button(new Rect(width - 90, 10, 80, 48), "Pausar")) SetPaused(true);
            GUI.matrix = previous;
            return;
        }
        float panelWidth = Mathf.Min(360f, width - 24f);
        GUILayout.BeginArea(new Rect((width - panelWidth) / 2f, (height - 290f) / 2f, panelWidth, 290f), GUI.skin.box);
        GUILayout.Label(IsGameOver ? "Sua luz precisa de cuidado" : "Uma pausa para respirar");
        GUILayout.Label(IsGameOver ? "Você pode tentar de novo. Cada passo conta." : "Continue quando estiver pronta.");
        GUILayout.Space(4);
        if (GUILayout.Button(GentlePace ? "Ritmo tranquilo · voltar ao normal" :
            "Usar ritmo tranquilo · luz dura o dobro", GUILayout.Height(40))) TogglePace();
        if (!IsGameOver && GUILayout.Button("Continuar", GUILayout.Height(40))) SetPaused(false);
        if (GUILayout.Button("Tentar novamente (R)", GUILayout.Height(40))) Restart();
        if (GUILayout.Button("Voltar ao menu", GUILayout.Height(40)))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Menu");
        }
        GUILayout.EndArea();
        GUI.matrix = previous;
    }
}
