using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Color = UnityEngine.Color;

public class DeepFocusSystem : MonoBehaviour {
    [Header("Ustawienia Glebokiego Skupienia (Lewy Shift)")]
    public KeyCode activationKey = KeyCode.LeftShift;
    [Range(0.05f, 0.5f)]
    public float slowMotionScale = 0.2f;
    public float maxDuration = 15f;
    public float cooldownDuration = 60f;

    private bool isActive = false;
    private float remainingDuration = 0f;
    private float cooldownTimer = 0f;

    // Post-processing (czarno-bialy obraz w URP)
    private Volume grayscaleVolume;
    private ColorAdjustments colorAdjustments;

    // Elementy UI
    private GameObject topVialRoot;
    private Image topVialFillImg;
    private Image readyIndicatorImg;

    private Sprite capsuleSprite;
    private Sprite shadowSprite;
    private Sprite circleSprite;

    public bool IsDeepFocusActive => isActive;
    public bool IsReady => !isActive && cooldownTimer <= 0f;

    void Start()
    {
        SetupGrayscalePostProcessing();
        CreateUISprites();
        BuildDeepFocusUI();

        topVialRoot.SetActive(false);
    }

    void SetupGrayscalePostProcessing()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            UniversalAdditionalCameraData camData = mainCam.GetComponent(typeof(UniversalAdditionalCameraData)) as UniversalAdditionalCameraData;
            if (camData != null)
            {
                camData.renderPostProcessing = true;
            }
        }

        GameObject volObj = new GameObject("DeepFocus_GrayscaleVolume");
        volObj.transform.SetParent(transform, false);

        grayscaleVolume = volObj.AddComponent(typeof(Volume)) as Volume;
        grayscaleVolume.isGlobal = true;
        grayscaleVolume.priority = 100f;
        grayscaleVolume.weight = 0f;

        VolumeProfile profile = ScriptableObject.CreateInstance(typeof(VolumeProfile)) as VolumeProfile;
        colorAdjustments = ScriptableObject.CreateInstance(typeof(ColorAdjustments)) as ColorAdjustments;
        colorAdjustments.active = true;
        colorAdjustments.saturation.overrideState = true;
        colorAdjustments.saturation.value = -100f;

        profile.components.Add(colorAdjustments);
        grayscaleVolume.profile = profile;
    }

    void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            if (Input.GetKeyDown(activationKey))
            {
                if (!isActive && cooldownTimer <= 0f)
                {
                    ActivateDeepFocus();
                }
                else if (isActive)
                {
                    DeactivateDeepFocus();
                }
            }
        }

        if (isActive)
        {
            remainingDuration -= Time.unscaledDeltaTime;
            if (remainingDuration <= 0f)
            {
                DeactivateDeepFocus();
            }
        }
        else if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.unscaledDeltaTime;
            if (cooldownTimer < 0f) cooldownTimer = 0f;
        }

        UpdateUI();
    }

    void ActivateDeepFocus()
    {
        isActive = true;
        remainingDuration = maxDuration;

        Time.timeScale = slowMotionScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        if (grayscaleVolume != null) grayscaleVolume.weight = 1f;
        if (topVialRoot != null) topVialRoot.SetActive(true);
    }

    void DeactivateDeepFocus()
    {
        isActive = false;
        remainingDuration = 0f;
        cooldownTimer = cooldownDuration;

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        if (grayscaleVolume != null) grayscaleVolume.weight = 0f;
        if (topVialRoot != null) topVialRoot.SetActive(false);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }

    void UpdateUI()
    {
        if (isActive && topVialFillImg != null)
        {
            topVialFillImg.fillAmount = Mathf.Clamp01(remainingDuration / maxDuration);
        }

        if (readyIndicatorImg != null)
        {
            if (IsReady)
            {
                readyIndicatorImg.color = new Color(0.22f, 0.88f, 0.42f, 0.95f);
            }
            else
            {
                readyIndicatorImg.color = new Color(1f, 1f, 1f, 0.08f);
            }
        }
    }

    void CreateUISprites()
    {
        int width = 420;
        int height = 36;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Texture2D shadowTex = new Texture2D(width + 16, height + 16, TextureFormat.RGBA32, false);

        float radius = height * 0.5f - 1f;
        float leftCenter = radius + 1f;
        float rightCenter = width - radius - 1f;
        float centerY = height * 0.5f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float clampedX = Mathf.Clamp(x, leftCenter, rightCenter);
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(clampedX, centerY));
                float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        capsuleSprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));

        int sWidth = width + 16;
        int sHeight = height + 16;
        float sRadius = sHeight * 0.5f;
        float sLeft = sRadius;
        float sRight = sWidth - sRadius;
        float sCenterY = sHeight * 0.5f;

        for (int y = 0; y < sHeight; y++)
        {
            for (int x = 0; x < sWidth; x++)
            {
                float clampedX = Mathf.Clamp(x, sLeft, sRight);
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(clampedX, sCenterY));
                float alpha = Mathf.Clamp01((sRadius - dist) / 8f);
                alpha = alpha * alpha * 0.65f;
                shadowTex.SetPixel(x, y, new Color(0f, 0f, 0f, alpha));
            }
        }
        shadowTex.Apply();
        shadowSprite = Sprite.Create(shadowTex, new Rect(0, 0, sWidth, sHeight), new Vector2(0.5f, 0.5f));

        int cSize = 64;
        Texture2D cTex = new Texture2D(cSize, cSize, TextureFormat.RGBA32, false);
        float cCenter = cSize * 0.5f;
        float cRadius = cSize * 0.5f - 2f;

        for (int y = 0; y < cSize; y++)
        {
            for (int x = 0; x < cSize; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cCenter, cCenter));
                float alpha = Mathf.Clamp01(cRadius - dist + 0.5f);
                cTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        cTex.Apply();
        circleSprite = Sprite.Create(cTex, new Rect(0, 0, cSize, cSize), new Vector2(0.5f, 0.5f));
    }

    void BuildDeepFocusUI()
    {
        GameObject canvasObj = new GameObject("DeepFocus_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 6;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // 1. Wieksze kolko gotowosci powyzej fiolek przetrwania po lewej stronie ekranu
        GameObject indicatorBorder = new GameObject("DeepFocus_ReadyBorder");
        indicatorBorder.transform.SetParent(canvasObj.transform, false);
        RectTransform indBorderRect = indicatorBorder.AddComponent(typeof(RectTransform)) as RectTransform;
        indBorderRect.anchorMin = new Vector2(0f, 0f);
        indBorderRect.anchorMax = new Vector2(0f, 0f);
        indBorderRect.pivot = new Vector2(0.5f, 0.5f);
        indBorderRect.sizeDelta = new Vector2(38f, 38f);
        indBorderRect.anchoredPosition = new Vector2(68f, 158f);

        Image borderCircleImg = indicatorBorder.AddComponent(typeof(Image)) as Image;
        borderCircleImg.sprite = circleSprite;
        borderCircleImg.color = new Color(0.85f, 0.78f, 0.55f, 0.55f);

        GameObject indicatorFill = CreateCenteredChild("DeepFocus_ReadyCircle", indicatorBorder.transform, new Vector2(32f, 32f), Vector2.zero);
        readyIndicatorImg = indicatorFill.AddComponent(typeof(Image)) as Image;
        readyIndicatorImg.sprite = circleSprite;
        readyIndicatorImg.color = new Color(0.22f, 0.88f, 0.42f, 0.95f);

        // 2. Fiolka uciekajacego czasu na samej gorze ekranu (aktywna tylko podczas skupienia)
        Vector2 topVialSize = new Vector2(360f, 20f);
        topVialRoot = new GameObject("TopTimeVial_Root");
        topVialRoot.transform.SetParent(canvasObj.transform, false);
        RectTransform topRect = topVialRoot.AddComponent(typeof(RectTransform)) as RectTransform;
        topRect.anchorMin = new Vector2(0.5f, 1f);
        topRect.anchorMax = new Vector2(0.5f, 1f);
        topRect.pivot = new Vector2(0.5f, 0.5f);
        topRect.sizeDelta = topVialSize;
        topRect.anchoredPosition = new Vector2(0f, -42f);

        GameObject shadowObj = CreateCenteredChild("DropShadow", topVialRoot.transform, new Vector2(topVialSize.x + 14f, topVialSize.y + 14f), new Vector2(3f, -4f));
        Image shadowImg = shadowObj.AddComponent(typeof(Image)) as Image;
        shadowImg.sprite = shadowSprite;
        shadowImg.color = Color.white;

        GameObject borderObj = CreateCenteredChild("Border", topVialRoot.transform, topVialSize, Vector2.zero);
        Image borderImg = borderObj.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = capsuleSprite;
        borderImg.color = new Color(0.9f, 0.9f, 0.95f, 0.85f);

Vector2 innerSize = new Vector2(topVialSize.x - 4f, topVialSize.y - 4f);
        GameObject glassObj = CreateCenteredChild("GlassBG_Mask", topVialRoot.transform, innerSize, Vector2.zero);
        Image glassImg = glassObj.AddComponent(typeof(Image)) as Image;
        glassImg.sprite = capsuleSprite;
        glassImg.color = new Color(0.06f, 0.06f, 0.08f, 0.92f);
        Mask vialMask = glassObj.AddComponent(typeof(Mask)) as Mask;
        vialMask.showMaskGraphic = true;
        GameObject fillObj = CreateCenteredChild("TimeFill", glassObj.transform, innerSize, Vector2.zero);
        topVialFillImg = fillObj.AddComponent(typeof(Image)) as Image;
        topVialFillImg.sprite = capsuleSprite;
        topVialFillImg.color = new Color(0.92f, 0.94f, 0.98f, 0.95f);
        topVialFillImg.type = Image.Type.Filled;
        topVialFillImg.fillMethod = Image.FillMethod.Horizontal;
        topVialFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        topVialFillImg.fillAmount = 1f;
    }
    GameObject CreateCenteredChild(string name, Transform parent, Vector2 size, Vector2 anchoredPos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent(typeof(RectTransform)) as RectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;
        return obj;
    }
}