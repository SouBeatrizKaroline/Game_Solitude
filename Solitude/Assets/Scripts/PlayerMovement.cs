using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
#if SOLITUDE_PREVIEW
    [System.NonSerialized]
#endif
    [Min(0f)] public float coyoteTime = 0.12f;
#if SOLITUDE_PREVIEW
    [System.NonSerialized]
#endif
    [Min(0f)] public float jumpBuffer = 0.12f;
    private Rigidbody2D rb;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    private float horizontal;
    private bool requireNeutral;
    internal float ReadAxis(float raw)
    {
        if (Mathf.Abs(raw) <= .12f) { requireNeutral = false; return 0f; }
        return requireNeutral ? 0f : raw;
    }
    private float lastGrounded = float.NegativeInfinity;
    private float lastJumpPressed = float.NegativeInfinity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    // Keep drawing and hit testing in the same safe-area coordinates (top left).
    private Rect left, right, jump;
    private int directionFinger = -1;
    private int jumpFinger = -1;
    private Rect inputArea;
    private bool touchJumpQueued;

    internal void CheckInputArea(Rect area)
    {
        if (inputArea == area) return;
        inputArea = area;
        if (directionFinger >= 0) horizontal = 0f;
        directionFinger = jumpFinger = -1;
        // A finger can have lifted while its buffered jump is still waiting for a landing.
        if (touchJumpQueued) lastJumpPressed = float.NegativeInfinity;
        touchJumpQueued = false;
    }

    internal void QueueJump(bool fromTouch)
    {
        lastJumpPressed = Time.time;
        touchJumpQueued = fromTouch;
    }
    private GUIStyle controlStyle;

    void LayoutControls()
    {
        Rect safe = Screen.safeArea;
        float size = Mathf.Min(safe.width * .195f, safe.height * .18f);
        float margin = size * .24f;
        float y = Screen.height - safe.yMin - margin - size;
        left = new Rect(safe.xMin + margin, y, size, size);
        right = new Rect(left.xMax + margin * .5f, y, size, size);
        jump = new Rect(safe.xMax - margin - size * 1.2f, y, size * 1.2f, size);
    }

    void ReadTouches()
    {
        LayoutControls();
        CheckInputArea(Screen.safeArea);
        int steering = -1;
        bool held = false;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);
            bool began = touch.phase == TouchPhase.Began;
            if (began && jump.Contains(point))
            {
                jumpFinger = touch.fingerId;
                QueueJump(true);
            }
            if (touch.fingerId == jumpFinger) held = true;
            bool onLeft = left.Contains(point), onRight = right.Contains(point);
            bool retained = !began && directionFinger == touch.fingerId;
            if (!retained && (!began || steering >= 0 || !(onLeft || onRight))) continue;
            steering = touch.fingerId;
            // The gap between the arrows is a neutral position when sliding a thumb.
            horizontal = onLeft ? -1f : onRight ? 1f : 0f;
        }
        directionFinger = steering;
        if (!held) jumpFinger = -1;
    }

    void OnGUI()
    {
        if (!Input.touchSupported || Time.timeScale == 0f || Event.current.type != EventType.Repaint) return;
        LayoutControls();
        Color previous = GUI.color;
        if (controlStyle == null) controlStyle = new GUIStyle(GUI.skin.box);
        GUIStyle style = controlStyle;
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = Mathf.RoundToInt(left.width * .28f);
        GUI.color = horizontal < 0f ? Color.white : new Color(.84f, .88f, 1f, .78f);
        GUI.Box(left, "‹", style);
        GUI.color = horizontal > 0f ? Color.white : new Color(.84f, .88f, 1f, .78f);
        GUI.Box(right, "›", style);
        GUI.color = jumpFinger >= 0 ? Color.white : new Color(1f, .88f, .74f);
        GUI.Box(jump, "Pular", style);
        GUI.color = previous;
    }

    internal void ClearInput()
    {
        directionFinger = jumpFinger = -1;
        touchJumpQueued = false;
        requireNeutral = true;
        horizontal = 0f;
        lastJumpPressed = float.NegativeInfinity;
    }

    void OnDisable() { ClearInput(); lastGrounded = float.NegativeInfinity; }
    void OnApplicationFocus(bool focused) { if (!focused) ClearInput(); }
    void OnApplicationPause(bool paused) { if (paused) ClearInput(); }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            ClearInput();
            return;
        }
        horizontal = ReadAxis(Input.GetAxisRaw("Horizontal"));
        if (Input.touchSupported) ReadTouches();
        if (Input.GetButtonDown("Jump")) QueueJump(false);
    }

    void FixedUpdate()
    {
        if (Input.touchSupported) CheckInputArea(Screen.safeArea);
        // Upward contact normals distinguish floors from walls and our own colliders.
        int count = rb.GetContacts(contacts);
        if (rb.velocity.y <= 0.1f)
            for (int i = 0; i < count; i++)
                if (contacts[i].normal.y > 0.5f) lastGrounded = Time.time;

        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);
        if (Time.time - lastJumpPressed <= jumpBuffer && Time.time - lastGrounded <= coyoteTime)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            touchJumpQueued = false;
            lastJumpPressed = lastGrounded = float.NegativeInfinity;
        }
    }
}
