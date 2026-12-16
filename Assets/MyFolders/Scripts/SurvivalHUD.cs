using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(MageStats))]
public class SurvivalHUD : MonoBehaviour {
    private MageStats mageStats;

    private Image staminaFillImg;
    private Image hungerFillImg;
    private Image thirstFillImg;

    private Sprite capsuleSprite;
    private Sprite shadowSprite;
    private Font defaultFont;

    void Start()
    {
        mageStats = GetComponent(typeof(MageStats)) as MageStats;
        defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        CreateRoundedSprites();
        BuildHorizontalVialsUI();
    }

    void Update()
    {
        if (mageStats == null) return;

        UpdateVialFill(staminaFillImg, mageStats.stamina / 100f, new Color(0.25f, 0.85f, 0.45f, 0.92f));
        UpdateVialFill(hungerFillImg, mageStats.hunger / 100f, new Color(0.95f, 0.6f, 0.15f, 0.92f));
        UpdateVialFill(thirstFillImg, mageStats.thirst / 100f, new Color(0.2f, 0.75f, 0.95f, 0.92f));
    }

    void UpdateVialFill(Image fillImg, float ratio, Color normalColor)
    {
        if (fillImg == null) return;

        fillImg.fillAmount = Mathf.Clamp01(ratio);

        if (ratio < 0.25f)
        {
            float pulse = (Mathf.Sin(Time.time * 6f) + 1f) * 0.5f;
            fillImg.color = Color.Lerp(normalColor, new Color(1f, 0.2f, 0.2f, 0.95f), pulse);
        }
        else
        {
            fillImg.color = normalColor;
        }
    }

    void CreateRoundedSprites()
    {
        // Generujemy gladka teksture zaokraglonej fiolki (420x36 px) oraz miekkiego cienia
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

        // Miekki, rozmyty cien pod fiolka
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
    }

    void BuildHorizontalVialsUI()
    {
        GameObject canvasObj = new GameObject("SurvivalHUD_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        float vialWidth = 215f;
        float vialHeight = 18f;
        float rowSpacing = 30f;
        float posX = 160f;
        float baseY = 52f;

        // 1. Fiolka Zmeczenia (gora)
        staminaFillImg = CreateHorizontalVial(
            "Vial_Stamina",
            canvasObj.transform,
            new Vector2(posX, baseY + rowSpacing * 2f),
            new Vector2(vialWidth, vialHeight),
            new Color(0.25f, 0.85f, 0.45f, 0.92f),
            "Z"
        );

        // 2. Fiolka Glodu (srodek)
        hungerFillImg = CreateHorizontalVial(
            "Vial_Hunger",
            canvasObj.transform,
            new Vector2(posX, baseY + rowSpacing),
            new Vector2(vialWidth, vialHeight),
            new Color(0.95f, 0.6f, 0.15f, 0.92f),
            "G"
        );

        // 3. Fiolka Pragnienia (dol)
        thirstFillImg = CreateHorizontalVial(
            "Vial_Thirst",
            canvasObj.transform,
            new Vector2(posX, baseY),
            new Vector2(vialWidth, vialHeight),
            new Color(0.2f, 0.75f, 0.95f, 0.92f),
            "P"
        );
    }

    Image CreateHorizontalVial(string name, Transform parent, Vector2 anchoredPos, Vector2 size, Color liquidColor, string shortLabel)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        RectTransform rootRect = root.AddComponent(typeof(RectTransform)) as RectTransform;
        rootRect.anchorMin = new Vector2(0f, 0f);
        rootRect.anchorMax = new Vector2(0f, 0f);
        rootRect.pivot = new Vector2(0.5f, 0.5f);
        rootRect.sizeDelta = size;
        rootRect.anchoredPosition = anchoredPos;

        // Lekki cien przesuniety delikatnie w dol i w prawo
        GameObject shadowObj = CreateCenteredChild("DropShadow", root.transform, new Vector2(size.x + 12f, size.y + 12f), new Vector2(3f, -4f));
        Image shadowImg = shadowObj.AddComponent(typeof(Image)) as Image;
        shadowImg.sprite = shadowSprite;
        shadowImg.color = Color.white;

        // Zloto-mosiezna obwodka zaokraglonej fiolki
        GameObject borderObj = CreateCenteredChild("Border", root.transform, size, Vector2.zero);
        Image borderImg = borderObj.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = capsuleSprite;
        borderImg.color = new Color(0.85f, 0.78f, 0.55f, 0.78f);

        // Ciemne szklo wnetrza z maska przycinajaca plyn do zaokraglonego ksztaltu
        Vector2 innerSize = new Vector2(size.x - 4f, size.y - 4f);
        GameObject glassObj = CreateCenteredChild("GlassBG_Mask", root.transform, innerSize, Vector2.zero);
        Image glassImg = glassObj.AddComponent(typeof(Image)) as Image;
        glassImg.sprite = capsuleSprite;
        glassImg.color = new Color(0.07f, 0.08f, 0.11f, 0.9f);
        Mask vialMask = glassObj.AddComponent(typeof(Mask)) as Mask;
        vialMask.showMaskGraphic = true;

        // Poziome wypelnienie plynem od lewej do prawej
        GameObject fillObj = CreateCenteredChild("LiquidFill", glassObj.transform, innerSize, Vector2.zero);
        Image fillImg = fillObj.AddComponent(typeof(Image)) as Image;
        fillImg.sprite = capsuleSprite;
        fillImg.color = liquidColor;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImg.fillAmount = 1f;

        // Korek na prawym koncu fiolki
        GameObject capObj = CreateCenteredChild("VialCap", root.transform, new Vector2(7f, size.y * 0.62f), new Vector2((size.x * 0.5f) + 3.5f, 0f));
        Image capImg = capObj.AddComponent(typeof(Image)) as Image;
        capImg.sprite = capsuleSprite;
        capImg.color = new Color(0.55f, 0.42f, 0.28f, 0.95f);

        // Dyskretna litera po lewej stronie fiolki (Z, G, P)
        GameObject labelObj = CreateCenteredChild("Label", root.transform, new Vector2(24f, 22f), new Vector2(-(size.x * 0.5f) - 18f, 0f));
        Text labelTxt = labelObj.AddComponent(typeof(Text)) as Text;
        labelTxt.font = defaultFont;
        labelTxt.fontSize = 14;
        labelTxt.fontStyle = FontStyle.Bold;
        labelTxt.alignment = TextAnchor.MiddleCenter;
        labelTxt.color = new Color(0.92f, 0.9f, 0.82f, 0.9f);
        labelTxt.text = shortLabel;

        return fillImg;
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
