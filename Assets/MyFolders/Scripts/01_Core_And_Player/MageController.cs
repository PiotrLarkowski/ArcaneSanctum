using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MageController : MonoBehaviour {
    [Header("Ruch Maga")]
    public float moveSpeed = 6f;
    public float gravity = -19.62f;

    [Header("Kamera FPP / TPP (Swobodne rozgladanie myszka)")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float eyeHeight = 0.6f;
    public float maxThirdPersonDistance = 5f;
    public float zoomSpeed = 4f;
    public float zoomSmoothness = 12f;
    public float maxZoomTiltAngle = 18f;

    private float targetZoom = 0f;
    private float currentZoom = 0f;
    private float xRotation = 0f;

    public bool IsFirstPerson => currentZoom <= 0.15f;

    [Header("Taktyczne Skupienie (Styl NFS: Carbon)")]
    public KeyCode focusKey = KeyCode.Tab;
    [Range(0.05f, 0.5f)]
    public float slowMotionScale = 0.15f;
    public bool isTacticalFocusActive = false;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isMenuOpen = false;
    private bool isDrawingRune = false;
    private int startupFrames = 0;
    private Texture2D invisibleCursorTex;

    void Start()
    {
        controller = GetComponent(typeof(CharacterController)) as CharacterController;
        CreateInvisibleCursor();

        xRotation = 0f;
        targetZoom = 0f;
        currentZoom = 0f;
        startupFrames = 0;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall += ForceFocusGameView;
#endif
        LockCursor();
    }

    void CreateInvisibleCursor()
    {
        invisibleCursorTex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        invisibleCursorTex.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
        invisibleCursorTex.Apply();
    }

#if UNITY_EDITOR
    void ForceFocusGameView()
    {
        if (this == null) return;
        System.Type gameViewType = typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gameViewType != null)
        {
            UnityEditor.EditorWindow gameView = UnityEditor.EditorWindow.GetWindow(gameViewType);
            if (gameView != null)
            {
                gameView.Focus();
            }
        }
        if (!isMenuOpen && !isDrawingRune) LockCursor();
    }
#endif

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !isMenuOpen && !isDrawingRune)
        {
            LockCursor();
        }
    }

    public void SetMenuCursorMode(bool menuOpen)
    {
        isMenuOpen = menuOpen;
        if (isMenuOpen)
        {
            UnlockCursor();
        }
        else if (!isDrawingRune)
        {
            LockCursor();
        }
    }

    public void SetRuneDrawingMode(bool drawing)
    {
        isDrawingRune = drawing;
        if (isDrawingRune)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
        }
        else if (!isMenuOpen)
        {
            LockCursor();
        }
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (invisibleCursorTex != null)
        {
            Cursor.SetCursor(invisibleCursorTex, Vector2.zero, CursorMode.ForceSoftware);
        }
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    void Update()
    {
        if (!isMenuOpen)
        {
            if (!isDrawingRune && (Cursor.visible || Cursor.lockState != CursorLockMode.Locked))
            {
                LockCursor();
            }

            if (!isDrawingRune)
            {
                HandleCameraAndZoom();
            }
            HandleMovement();
        }
        else
        {
            ApplyGravityOnly();
        }
    }

    void HandleTacticalFocus()
    {
        if (Input.GetKeyDown(focusKey))
        {
            isTacticalFocusActive = !isTacticalFocusActive;
            Time.timeScale = isTacticalFocusActive ? slowMotionScale : 1f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }
    }

    void HandleCameraAndZoom()
    {
        if (startupFrames < 2)
        {
            startupFrames++;
        }
        else
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            targetZoom = Mathf.Clamp(targetZoom - scroll * zoomSpeed, 0f, maxThirdPersonDistance);
        }

        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.unscaledDeltaTime * zoomSmoothness);

        float zoomRatio = (maxThirdPersonDistance > 0f) ? (currentZoom / maxThirdPersonDistance) : 0f;
        float autoTilt = zoomRatio * maxZoomTiltAngle;

        float finalPitch = Mathf.Clamp(xRotation + autoTilt, -85f, 85f);
        Quaternion camRotation = Quaternion.Euler(finalPitch, 0f, 0f);
        cameraTransform.localRotation = camRotation;

        Vector3 headPos = new Vector3(0f, eyeHeight, 0f);
        Vector3 zoomOffset = camRotation * new Vector3(0f, 0f, -currentZoom);
        cameraTransform.localPosition = headPos + zoomOffset;
    }

    void HandleMovement()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void ApplyGravityOnly()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}