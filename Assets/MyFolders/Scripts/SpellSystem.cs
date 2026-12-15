using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[System.Serializable]
public class SpellData {
    public string spellName;
    public Color spellColor;
    public float focusCost = 10f;

    [Header("Progresja Zaklecia (Skala 1-9)")]
    [Range(1, 9)] public int currentLevel = 1;
    [Range(0f, 1f)] public float levelProgress = 0f;
    public float xpPerCast = 0.25f;

    [Header("System Progow i Biblioteki")]
    public int currentLevelCap = 3;
    public bool isBlockedByThreshold => currentLevel >= currentLevelCap && levelProgress >= 1f;
}

public class SpellSystem : MonoBehaviour {
    [Header("Konfiguracja Paska 1-6 i Kombinacji")]
    public List<SpellData> actionBarSpells = new List<SpellData>();
    public KeyCode libraryStudyKey = KeyCode.B;
    public int maxElementsInCombo = 5;

    private List<int> queuedElements = new List<int>();

    private MageStats mageStats;
    private MageController mageController;
    private Image focusBarFill;
    private RectTransform focusCostPreviewRect;
    private Image focusCostPreviewImg;
    private float focusBarMaxWidth = 454f;

    private Image crosshairImg;
    private List<Image> slotFillImages = new List<Image>();
    private List<Text> slotLevelTexts = new List<Text>();
    private List<Image> comboOrbImages = new List<Image>();
    private Sprite whiteSprite;
    private Sprite circleSprite;

    void Start()
    {
        mageStats = GetComponent(typeof(MageStats)) as MageStats;
        mageController = GetComponent(typeof(MageController)) as MageController;
        CreateSprites();
        SetupDefaultSpells();
        BuildMinimalistUI();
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

    void SetupDefaultSpells()
    {
        if (actionBarSpells.Count > 0) return;

        actionBarSpells.Add(new SpellData { spellName = "Ogien", spellColor = new Color(0.95f, 0.3f, 0.1f), focusCost = 8f, xpPerCast = 0.35f });
        actionBarSpells.Add(new SpellData { spellName = "Lod", spellColor = new Color(0.2f, 0.75f, 1f), focusCost = 10f, xpPerCast = 0.35f });
        actionBarSpells.Add(new SpellData { spellName = "Blyskawica", spellColor = new Color(0.65f, 0.35f, 1f), focusCost = 12f, xpPerCast = 0.35f });
        actionBarSpells.Add(new SpellData { spellName = "Przestrzen", spellColor = new Color(0.2f, 0.9f, 0.6f), focusCost = 14f, xpPerCast = 0.35f });
        actionBarSpells.Add(new SpellData { spellName = "Bariera", spellColor = new Color(1f, 0.85f, 0.2f), focusCost = 16f, xpPerCast = 0.35f });
        actionBarSpells.Add(new SpellData { spellName = "Piorun", spellColor = new Color(0.95f, 0.95f, 1f), focusCost = 25f, xpPerCast = 0.25f });
    }

    void Update()
    {
        for (int i = 0; i < 6 && i < actionBarSpells.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                AddElementToCombo(i);
            }
        }

        // Spacja lub srodkowy przycisk myszy resetuje wybrane zywioly do zera
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(2))
        {
            queuedElements.Clear();
            Debug.Log("Zresetowano wybrane zywioly do zera.");
        }

        // LPM wyzwala kombinacje
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            CastQueuedCombo();
        }

        if (Input.GetKeyDown(libraryStudyKey))
        {
            StudyInLibrary();
        }

        UpdateUI();
    }

    void AddElementToCombo(int slotIndex)
    {
        if (queuedElements.Count < maxElementsInCombo)
        {
            queuedElements.Add(slotIndex);
        }
        else
        {
            Debug.Log("Osiagnieto limit 5 zywiolow w kombinacji! Uzyj LPM lub Spacji.");
        }
    }

    float CalculateQueuedFocusCost()
    {
        float totalCost = 0f;
        foreach (int idx in queuedElements)
        {
            SpellData s = actionBarSpells[idx];
            totalCost += s.focusCost * (1f - (s.currentLevel - 1) * 0.04f);
        }
        return totalCost;
    }

    void CastQueuedCombo()
    {
        if (queuedElements.Count == 0) return;

        float totalFocusCost = CalculateQueuedFocusCost();
        List<string> comboNames = new List<string>();

        foreach (int idx in queuedElements)
        {
            comboNames.Add(actionBarSpells[idx].spellName);
        }

        if (!mageStats.TrySpendFocus(totalFocusCost)) return;

        Debug.Log($"[LPM] Wyzwolono kombinacje ({queuedElements.Count}/5): {string.Join(" + ", comboNames)} | Koszt Focusu: {totalFocusCost:F1}");

        foreach (int idx in queuedElements)
        {
            AdvanceSpellProgress(actionBarSpells[idx]);
        }

        queuedElements.Clear();
    }

    void AdvanceSpellProgress(SpellData spell)
    {
        if (spell.currentLevel < 9 && !spell.isBlockedByThreshold)
        {
            spell.levelProgress += spell.xpPerCast;

            if (spell.levelProgress >= 1f)
            {
                if (spell.currentLevel < spell.currentLevelCap)
                {
                    spell.currentLevel++;
                    spell.levelProgress = 0f;
                    Debug.Log($"AWANS ZAKLECIA: {spell.spellName} osiagnelo poziom {spell.currentLevel}!");
                }
                else
                {
                    spell.levelProgress = 1f;
                    Debug.Log($"[PROG] '{spell.spellName}' osiagnelo prog poziomu {spell.currentLevelCap}! Odwiedz Biblioteke (klawisz B).");
                }
            }
        }
    }

    void StudyInLibrary()
    {
        int unlockedCount = 0;
        foreach (var spell in actionBarSpells)
        {
            if (spell.isBlockedByThreshold && spell.currentLevelCap < 9)
            {
                spell.currentLevelCap = Mathf.Min(9, spell.currentLevelCap + 3);
                spell.currentLevel++;
                spell.levelProgress = 0f;
                unlockedCount++;
            }
        }

        if (unlockedCount > 0)
            Debug.Log($"[BIBLIOTEKA] Przelamano prog i awansowano {unlockedCount} zaklec.");
        else
            Debug.Log("[BIBLIOTEKA] Zadne zaklecie nie osiagnelo jeszcze wymaganego progu.");
    }

    void BuildMinimalistUI()
    {
        GameObject canvasObj = new GameObject("MageHUD_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Punkt celowania na samym srodku ekranu (widoczny tylko w pelnym FPP)
        GameObject crosshairObj = CreateCenteredChild("Crosshair_FPP", canvasObj.transform, new Vector2(8, 8), Vector2.zero);
        crosshairImg = crosshairObj.AddComponent(typeof(Image)) as Image;
        crosshairImg.sprite = circleSprite;
        crosshairImg.color = new Color(1f, 1f, 1f, 0.85f);

        // 5 Kulek kombinacji zywiolow powyzej paska Skupienia
        float orbSize = 26f;
        float orbSpacing = 12f;
        float totalOrbsWidth = (orbSize * maxElementsInCombo) + (orbSpacing * (maxElementsInCombo - 1));
        float startOrbX = -totalOrbsWidth / 2f + orbSize / 2f;

        for (int i = 0; i < maxElementsInCombo; i++)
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
            comboOrbImages.Add(orbImg);
        }

        // Pasek Skupienia (Focus)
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
        // Zolty polprzezroczysty pasek podgladu kosztu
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
        // 6 Slotow Zaklec (1-6)
        float slotSize = 68f;
        float spacing = 10f;
        float totalWidth = (slotSize * 6) + (spacing * 5);
        float startX = -totalWidth / 2f + slotSize / 2f;
        Font defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;
        for (int i = 0; i < 6; i++)
        {
            float posX = startX + i * (slotSize + spacing);
            GameObject slot = CreateUIElement($"SpellSlot_{i + 1}", canvasObj.transform, new Vector2(slotSize, slotSize), new Vector2(posX, 75));
            GameObject iconBgObj = CreateCenteredChild("IconBG", slot.transform, new Vector2(slotSize, slotSize), Vector2.zero);
            Image bgImg = iconBgObj.AddComponent(typeof(Image)) as Image;
            bgImg.sprite = whiteSprite;
            bgImg.color = actionBarSpells[i].spellColor * 0.55f;
            GameObject progressObj = CreateCenteredChild("ProgressFill", slot.transform, new Vector2(slotSize - 4, slotSize - 4), Vector2.zero);
            Image fillImg = progressObj.AddComponent(typeof(Image)) as Image;
            fillImg.sprite = whiteSprite;
            fillImg.color = new Color(1f, 1f, 1f, 0.45f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Vertical;
            fillImg.fillOrigin = (int)Image.OriginVertical.Bottom;
            fillImg.fillAmount = 0f;
            slotFillImages.Add(fillImg);
            GameObject keyObj = CreateCenteredChild("KeyText", slot.transform, new Vector2(22, 22), new Vector2(-21, 21));
            Text keyTxt = keyObj.AddComponent(typeof(Text)) as Text;
            keyTxt.font = defaultFont;
            keyTxt.fontSize = 13;
            keyTxt.alignment = TextAnchor.UpperLeft;
            keyTxt.color = new Color(1f, 1f, 1f, 0.75f);
            keyTxt.text = (i + 1).ToString();
            GameObject lvlObj = CreateCenteredChild("LevelText", slot.transform, new Vector2(40, 24), new Vector2(0, -20));
            Text lvlTxt = lvlObj.AddComponent(typeof(Text)) as Text;
            lvlTxt.font = defaultFont;
            lvlTxt.fontSize = 18;
            lvlTxt.fontStyle = FontStyle.Bold;
            lvlTxt.alignment = TextAnchor.MiddleCenter;
            lvlTxt.color = Color.white;
            lvlTxt.text = "1";
            slotLevelTexts.Add(lvlTxt);
        }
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
        // Pokazuj celownik wylacznie w pelnym przyblizeniu (FPP)
        if (crosshairImg != null && mageController != null)
        {
            crosshairImg.enabled = mageController.IsFirstPerson;
        }
        if (focusBarFill != null && mageStats != null)
        {
            float currentRatio = mageStats.currentFocus / mageStats.maxFocus;
            focusBarFill.fillAmount = currentRatio;
            if (focusCostPreviewRect != null)
            {
                float pendingCost = CalculateQueuedFocusCost();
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
        for (int i = 0; i < maxElementsInCombo; i++)
        {
            if (i < queuedElements.Count)
            {
                int spellIdx = queuedElements[i];
                comboOrbImages[i].color = actionBarSpells[spellIdx].spellColor;
            }
            else
            {
                comboOrbImages[i].color = Color.clear;
            }
        }
        for (int i = 0; i < 6 && i < actionBarSpells.Count; i++)
        {
            SpellData spell = actionBarSpells[i];
            slotFillImages[i].fillAmount = spell.levelProgress;
            slotFillImages[i].color = spell.isBlockedByThreshold
            ? new Color(1f, 0.9f, 0.4f, 0.75f)
            : new Color(1f, 1f, 1f, 0.45f);
            slotLevelTexts[i].text = spell.currentLevel.ToString();
        }
    }
}