using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(MageStats))]
[RequireComponent(typeof(SpellBook))]
[RequireComponent(typeof(SpellCaster))]
public class MageHUD : MonoBehaviour {
    private MageStats mageStats;
    private MageController mageController;
    private SpellBook spellBook;
    private SpellCaster spellCaster;

    private Image focusBarFill;
    private RectTransform focusCostPreviewRect;
    private Image focusCostPreviewImg;
    private float focusBarMaxWidth = 454f;

    private Image crosshairImg;
    private Image[] comboOrbImages;
    private Text comboSpellNameText;

    private Image diamondQBgImg;
    private Image diamondQFillImg;
    private Text diamondQLevelTxt;
    private Text diamondQCooldownTxt;

    private Image diamondEBgImg;
    private Image diamondEFillImg;
    private Text diamondELevelTxt;
    private Text diamondECooldownTxt;

    private Sprite whiteSprite;
    private Sprite circleSprite;

    void Start()
    {
        mageStats = GetComponent(typeof(MageStats)) as MageStats;
        mageController = GetComponent(typeof(MageController)) as MageController;
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
        spellCaster = GetComponent(typeof(SpellCaster)) as SpellCaster;

        CreateSprites();
        BuildMinimalistUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void CreateSprites()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        int size = 64;
        Texture2D circleTex = new Texture2D(size, size);
        float center = size / 2f;
        float radius = size / 2f - 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist <= radius)
                {
                    float alpha = Mathf.Clamp01((radius - dist) * 0.5f + 0.5f);
                    circleTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
                else
                {
                    circleTex.SetPixel(x, y, Color.clear);
                }
            }
        }
        circleTex.Apply();
        circleSprite = Sprite.Create(circleTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void BuildMinimalistUI()
    {
        GameObject canvasObj = new GameObject("MageHUD_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        Font defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        GameObject crosshairObj = CreateCenteredChild("Crosshair_FPP", canvasObj.transform, new Vector2(8, 8), Vector2.zero);
        crosshairImg = crosshairObj.AddComponent(typeof(Image)) as Image;
        crosshairImg.sprite = circleSprite;
        crosshairImg.color = new Color(1f, 1f, 1f, 0.85f);

        GameObject spellNameObj = CreateUIElement("ComboSpellName_Text", canvasObj.transform, new Vector2(360, 32), new Vector2(0, 194));
        comboSpellNameText = spellNameObj.AddComponent(typeof(Text)) as Text;
        comboSpellNameText.font = defaultFont;
        comboSpellNameText.fontSize = 18;
        comboSpellNameText.fontStyle = FontStyle.Bold;
        comboSpellNameText.alignment = TextAnchor.MiddleCenter;
        comboSpellNameText.color = new Color(1f, 0.92f, 0.65f, 1f);
        comboSpellNameText.text = "";

        int maxOrbs = spellCaster.maxElementsInCombo;
        comboOrbImages = new Image[maxOrbs];
        float orbSize = 26f;
        float orbSpacing = 12f;
        float totalOrbsWidth = (orbSize * maxOrbs) + (orbSpacing * (maxOrbs - 1));
        float startOrbX = -totalOrbsWidth / 2f + orbSize / 2f;

        for (int i = 0; i < maxOrbs; i++)
        {
            float orbX = startOrbX + i * (orbSize + orbSpacing);

            GameObject orbSlot = CreateUIElement($"ComboOrbSlot_{i + 1}", canvasObj.transform, new Vector2(orbSize + 4, orbSize + 4), new Vector2(orbX, 162));
            Image slotBg = orbSlot.AddComponent(typeof(Image)) as Image;
            slotBg.sprite = circleSprite;
            slotBg.color = new Color(0.08f, 0.08f, 0.12f, 0.65f);

            GameObject orbObj = CreateCenteredChild("OrbFill", orbSlot.transform, new Vector2(orbSize, orbSize), Vector2.zero);
            Image orbImg = orbObj.AddComponent(typeof(Image)) as Image;
            orbImg.sprite = circleSprite;
            orbImg.color = Color.clear;
            comboOrbImages[i] = orbImg;
        }

        GameObject focusBg = CreateUIElement("FocusBar_BG", canvasObj.transform, new Vector2(458, 16), new Vector2(0, 128));
        Image focusBgImg = focusBg.AddComponent(typeof(Image)) as Image;
        focusBgImg.sprite = whiteSprite;
        focusBgImg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

        GameObject focusFill = CreateCenteredChild("FocusBar_Fill", focusBg.transform, new Vector2(focusBarMaxWidth, 12), Vector2.zero);
        focusBarFill = focusFill.AddComponent(typeof(Image)) as Image;
        focusBarFill.sprite = whiteSprite;
        focusBarFill.color = new Color(0.25f, 0.65f, 1f, 1f);
        focusBarFill.type = Image.Type.Filled;
        focusBarFill.fillMethod = Image.FillMethod.Horizontal;

        GameObject previewObj = new GameObject("FocusCostPreview");
        previewObj.transform.SetParent(focusFill.transform, false);
        focusCostPreviewRect = previewObj.AddComponent(typeof(RectTransform)) as RectTransform;
        focusCostPreviewRect.anchorMin = new Vector2(0f, 0.5f);
        focusCostPreviewRect.anchorMax = new Vector2(0f, 0.5f);
        focusCostPreviewRect.pivot = new Vector2(1f, 0.5f);
        focusCostPreviewRect.sizeDelta = new Vector2(0f, 12f);
        focusCostPreviewImg = previewObj.AddComponent(typeof(Image)) as Image;
        focusCostPreviewImg.sprite = whiteSprite;
        focusCostPreviewImg.color = new Color(1f, 0.9f, 0.15f, 0.65f);

        float slotSize = 68f;
        float spacing = 10f;
        float totalWidth = (slotSize * 6) + (spacing * 5);
        float startX = -totalWidth / 2f + slotSize / 2f;

        for (int i = 0; i < 6; i++)
        {
            float posX = startX + i * (slotSize + spacing);
            GameObject slot = CreateUIElement($"ElementSlot_{i + 1}", canvasObj.transform, new Vector2(slotSize, slotSize), new Vector2(posX, 75));

            GameObject borderObj = CreateCenteredChild("Border", slot.transform, new Vector2(slotSize, slotSize), Vector2.zero);
            Image borderImg = borderObj.AddComponent(typeof(Image)) as Image;
            borderImg.sprite = whiteSprite;
            borderImg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

            GameObject iconBgObj = CreateCenteredChild("IconBG", slot.transform, new Vector2(slotSize - 4, slotSize - 4), Vector2.zero);
            Image bgImg = iconBgObj.AddComponent(typeof(Image)) as Image;
            bgImg.sprite = whiteSprite;
            bgImg.color = spellBook.baseElements[i].elementColor * 0.7f;

            GameObject keyObj = CreateCenteredChild("KeyText", slot.transform, new Vector2(22, 22), new Vector2(-21, 21));
            Text keyTxt = keyObj.AddComponent(typeof(Text)) as Text;
            keyTxt.font = defaultFont;
            keyTxt.fontSize = 14;
            keyTxt.fontStyle = FontStyle.Bold;
            keyTxt.alignment = TextAnchor.UpperLeft;
            keyTxt.color = new Color(1f, 1f, 1f, 0.85f);
            keyTxt.text = (i + 1).ToString();
        }

        float diamondSize = 64f;
        float sideOffset = (totalWidth / 2f) + 68f;

        CreateDiamondSpellSlot(
            "DiamondSlot_Q",
            canvasObj.transform,
            new Vector2(-sideOffset, 75),
            diamondSize,
            "Q",
            defaultFont,
            out diamondQBgImg,
            out diamondQFillImg,
            out diamondQLevelTxt,
            out diamondQCooldownTxt
        );

        CreateDiamondSpellSlot(
            "DiamondSlot_E",
            canvasObj.transform,
            new Vector2(sideOffset, 75),
            diamondSize,
            "E",
            defaultFont,
            out diamondEBgImg,
            out diamondEFillImg,
            out diamondELevelTxt,
            out diamondECooldownTxt
        );
    }

    void CreateDiamondSpellSlot(
        string name,
        Transform parent,
        Vector2 anchoredPos,
        float size,
        string keyLabel,
        Font font,
        out Image bgImg,
        out Image fillImg,
        out Text levelTxt,
        out Text cooldownTxt)
    {
        GameObject root = CreateUIElement(name, parent, new Vector2(size, size), anchoredPos);
        root.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

        GameObject borderObj = CreateCenteredChild("Border", root.transform, new Vector2(size, size), Vector2.zero);
        Image borderImg = borderObj.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = whiteSprite;
        borderImg.color = new Color(0.85f, 0.78f, 0.55f, 0.95f);

        float innerSize = size - 6f;
        GameObject bgObj = CreateCenteredChild("IconBG_Mask", root.transform, new Vector2(innerSize, innerSize), Vector2.zero);
        bgImg = bgObj.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
        Mask diamondMask = bgObj.AddComponent(typeof(Mask)) as Mask;
        diamondMask.showMaskGraphic = true;
        
float diagonalSize = innerSize * 1.42f;
        GameObject progressObj = CreateCenteredChild("ProgressFill", bgObj.transform, new Vector2(diagonalSize, diagonalSize), Vector2.zero);
        progressObj.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
        fillImg = progressObj.AddComponent(typeof(Image)) as Image;
        fillImg.sprite = whiteSprite;
        fillImg.color = new Color(1f, 1f, 1f, 0.45f);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Vertical;
        fillImg.fillOrigin = (int)Image.OriginVertical.Bottom;
        fillImg.fillAmount = 0f;
        GameObject uprightContainer = CreateCenteredChild("UprightTexts", root.transform, new Vector2(diagonalSize, diagonalSize), Vector2.zero);
        uprightContainer.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
        GameObject keyObj = CreateCenteredChild("KeyLabel", uprightContainer.transform, new Vector2(30, 22), new Vector2(0, 22));
        Text keyTxt = keyObj.AddComponent(typeof(Text)) as Text;
        keyTxt.font = font;
        keyTxt.fontSize = 13;
        keyTxt.fontStyle = FontStyle.Bold;
        keyTxt.alignment = TextAnchor.MiddleCenter;
        keyTxt.color = new Color(1f, 0.95f, 0.75f, 0.95f);
        keyTxt.text = keyLabel;
        // Licznik czasu odnowienia na samym srodku rombu
        GameObject cdObj = CreateCenteredChild("CooldownText", uprightContainer.transform, new Vector2(56, 26), Vector2.zero);
        cooldownTxt = cdObj.AddComponent(typeof(Text)) as Text;
        cooldownTxt.font = font;
        cooldownTxt.fontSize = 16;
        cooldownTxt.fontStyle = FontStyle.Bold;
        cooldownTxt.alignment = TextAnchor.MiddleCenter;
        cooldownTxt.color = new Color(1f, 0.35f, 0.35f, 1f);
        cooldownTxt.text = "";
        GameObject lvlObj = CreateCenteredChild("LevelText", uprightContainer.transform, new Vector2(40, 26), new Vector2(0, -18));
        levelTxt = lvlObj.AddComponent(typeof(Text)) as Text;
        levelTxt.font = font;
        levelTxt.fontSize = 17;
        levelTxt.fontStyle = FontStyle.Bold;
        levelTxt.alignment = TextAnchor.MiddleCenter;
        levelTxt.color = Color.white;
        levelTxt.text = "1";
    }
    GameObject CreateUIElement(string name, Transform parent, Vector2 size, Vector2 anchoredPos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent(typeof(RectTransform)) as RectTransform;
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;
        return obj;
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
    void UpdateUI()
    {
        if (crosshairImg != null && mageController != null)
        {
            crosshairImg.enabled = mageController.IsFirstPerson;
        }
        if (focusBarFill != null && mageStats != null)
        {
            float currentRatio = mageStats.currentFocus / mageStats.maxFocus;
            focusBarFill.fillAmount = currentRatio;
            if (focusCostPreviewRect != null && spellCaster != null)
            {
                float pendingCost = spellCaster.CalculateQueuedFocusCost();
                if (pendingCost > 0f && mageStats.currentFocus > 0f)
                {
                    float currentWidth = currentRatio * focusBarMaxWidth;
                    float costRatio = Mathf.Min(pendingCost, mageStats.currentFocus) / mageStats.maxFocus;
                    float previewWidth = costRatio * focusBarMaxWidth;
                    focusCostPreviewRect.anchoredPosition = new Vector2(currentWidth, 0f);
                    focusCostPreviewRect.sizeDelta = new Vector2(previewWidth, 12f);
                    focusCostPreviewImg.color = (pendingCost > mageStats.currentFocus)
                    ? new Color(1f, 0.25f, 0.25f, 0.75f)
                    : new Color(1f, 0.9f, 0.15f, 0.65f);
                }
                else
                {
                    focusCostPreviewRect.sizeDelta = new Vector2(0f, 12f);
                }
            }
        }
        if (spellCaster != null && spellBook != null)
        {
            ArrayList queued = spellCaster.QueuedElements;
            for (int i = 0; i < comboOrbImages.Length; i++)
            {
                if (i < queued.Count)
                {
                    int elemIdx = (int)queued[i];
                    comboOrbImages[i].color = spellBook.baseElements[elemIdx].elementColor;
                }
                else
                {
                    comboOrbImages[i].color = Color.clear;
                }
            }
            if (comboSpellNameText != null)
            {
                SpellData matched = spellCaster.GetMatchedSpell();
                if (matched != null)
                {
                    comboSpellNameText.text = matched.spellName.ToUpper();
                    comboSpellNameText.color = matched.IsOnCooldown
                    ? new Color(0.6f, 0.6f, 0.65f, 0.85f)
                    : Color.Lerp(matched.spellColor, Color.white, 0.55f);
                }
                else
                {
                    comboSpellNameText.text = "";
                }
            }
            UpdateDiamondSlotUI(spellBook.GetEquippedSpellQ(), diamondQBgImg, diamondQFillImg, diamondQLevelTxt, diamondQCooldownTxt);
            UpdateDiamondSlotUI(spellBook.GetEquippedSpellE(), diamondEBgImg, diamondEFillImg, diamondELevelTxt, diamondECooldownTxt);
        }
    }
    void UpdateDiamondSlotUI(SpellData spell, Image bgImg, Image fillImg, Text levelTxt, Text cooldownTxt)
    {
        if (spell == null)
        {
            bgImg.color = new Color(0.12f, 0.13f, 0.18f, 0.75f);
            fillImg.fillAmount = 0f;
            cooldownTxt.text = "";
            levelTxt.text = "-";
            return;
        }

        if (spell.IsOnCooldown)
        {
            bgImg.color = spell.spellColor * 0.22f;
            cooldownTxt.text = spell.currentCooldown.ToString("F1");
        }
        else
        {
            bgImg.color = spell.spellColor * 0.65f;
            cooldownTxt.text = "";
        }

        fillImg.fillAmount = spell.LevelProgressRatio;
        fillImg.color = spell.isBlockedByThreshold
            ? new Color(1f, 0.9f, 0.4f, 0.75f)
            : new Color(1f, 1f, 1f, 0.45f);

        levelTxt.text = $"{spell.CurrentTierRoman}·{spell.currentLevel}";
    }
}