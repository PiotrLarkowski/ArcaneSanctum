using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(SpellBook))]
public class SpellBookUI : MonoBehaviour {
    [Header("Ustawienia Ksiegi Czarow")]
    public KeyCode toggleKey = KeyCode.P;

    private SpellBook spellBook;
    private MageController mageController;
    private GameObject bookPanel;
    private Transform entriesContainer;
    private Text hintTxt;
    private Font defaultFont;
    private Sprite whiteSprite;
    private Sprite circleSprite;
    private Sprite ringSprite;
    private bool isOpen = false;

    private SpellSchool selectedSchool = SpellSchool.Destruction;
    private RectTransform[] schoolTabRects;
    private Image[] schoolTabImages;
    private Text[] schoolTabTexts;

    private ArrayList rowRects = new ArrayList();
    private ArrayList rowImages = new ArrayList();
    private ArrayList rowSpellIndices = new ArrayList();

    public bool IsOpen => isOpen;

    private GameObject tooltipPanel;
    private Text tooltipTitleTxt;
    private Text tooltipDescTxt;

    public void CloseBook()
    {
        isOpen = false;
        if (bookPanel != null) bookPanel.SetActive(false);

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(false);
        }
    }

    void Start()
    {
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
        mageController = GetComponent(typeof(MageController)) as MageController;
        defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        CreateSprites();
        BuildSpellBookCanvas();
        RefreshSpellList();

        bookPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (isOpen) CloseBook();
            else OpenBook();
            return;
        }

        if (isOpen)
        {
            HandleBookHoverAndBinding();
        }
    }

    void OpenBook()
    {
        isOpen = true;
        RefreshSpellList();
        bookPanel.SetActive(true);

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(true);
        }
    }

    void HandleBookHoverAndBinding()
    {
        Vector2 mousePos = Input.mousePosition;

        if (Input.GetMouseButtonDown(0) && schoolTabRects != null)
        {
            SpellSchool[] schools = new SpellSchool[]
            {
                SpellSchool.Destruction,
                SpellSchool.Restoration,
                SpellSchool.Illusion,
                SpellSchool.Curses,
                SpellSchool.Protection,
                SpellSchool.SpaceAndWard
            };

            for (int t = 0; t < schoolTabRects.Length; t++)
            {
                if (schoolTabRects[t] != null && RectTransformUtility.RectangleContainsScreenPoint(schoolTabRects[t], mousePos, null))
                {
                    SelectSchoolTab(schools[t]);
                    return;
                }
            }
        }
        int hoveredSpellIndex = -1;

        for (int i = 0; i < rowRects.Count; i++)
        {
            RectTransform rect = rowRects[i] as RectTransform;
            Image img = rowImages[i] as Image;
            int spellIdx = (int)rowSpellIndices[i];

            bool isHovered = RectTransformUtility.RectangleContainsScreenPoint(rect, mousePos, null);
            if (isHovered)
            {
                hoveredSpellIndex = spellIdx;
                img.color = new Color(0.24f, 0.25f, 0.34f, 0.96f);
            }
            else
            {
                img.color = new Color(0.12f, 0.13f, 0.18f, 0.9f);
            }
        }
        if (hoveredSpellIndex >= 0 && spellBook != null)
        {
            SpellData targetSpell = spellBook.knownSpells[hoveredSpellIndex];
            if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E))
            {
                if (!targetSpell.CanCastByQuickSlot) return;

                if (Input.GetKeyDown(KeyCode.Q))
                {
                    spellBook.equippedSpellIndexQ = hoveredSpellIndex;
                    RefreshSpellList();
                }
                else if (Input.GetKeyDown(KeyCode.E))
                {
                    spellBook.equippedSpellIndexE = hoveredSpellIndex;
                    RefreshSpellList();
                }
            }
            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(true);
                tooltipPanel.transform.position = mousePos + new Vector2(180f, -75f);
                tooltipTitleTxt.text = targetSpell.spellName.ToUpper() + "  (Poz. " + targetSpell.currentLevel + ")";
                string desc = string.IsNullOrEmpty(targetSpell.description) ? "Brak opisu zaklecia." : targetSpell.description;
                tooltipDescTxt.text = desc + "\n\nKoszt: " + targetSpell.GetEffectiveFocusCost().ToString("F1") + " | Czas rzucania: " + targetSpell.GetEffectiveCastTime().ToString("F1") + "s";
            }
        }
    }

    void CreateSprites()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        int size = 64;
        Texture2D circleTex = new Texture2D(size, size);
        Texture2D ringTex = new Texture2D(size, size);
        float center = size / 2f;
        float radius = size / 2f - 2f;
        float innerRingRadius = radius - 4.5f;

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
                else circleTex.SetPixel(x, y, Color.clear);

                if (dist <= radius && dist >= innerRingRadius) ringTex.SetPixel(x, y, Color.white);
                else ringTex.SetPixel(x, y, Color.clear);
            }
        }
        circleTex.Apply();
        ringTex.Apply();
        circleSprite = Sprite.Create(circleTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        ringSprite = Sprite.Create(ringTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void BuildSpellBookCanvas()
    {
        GameObject canvasObj = new GameObject("SpellBook_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        bookPanel = CreateCenteredChild("SpellBook_Panel", canvasObj.transform, new Vector2(820, 580), new Vector2(0, 20));
        Image panelBorder = bookPanel.AddComponent(typeof(Image)) as Image;
        panelBorder.sprite = whiteSprite;
        panelBorder.color = new Color(0.85f, 0.78f, 0.55f, 0.9f);

        GameObject innerBg = CreateCenteredChild("InnerBackground", bookPanel.transform, new Vector2(814, 574), Vector2.zero);
        Image bgImg = innerBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.07f, 0.08f, 0.11f, 0.95f);

        GameObject titleObj = CreateCenteredChild("TitleText", innerBg.transform, new Vector2(760, 34), new Vector2(0, 255));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 22;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.92f, 0.65f, 1f);
        titleTxt.text = "KSIEGA ZAKLEC — SZKOLY MAGII (P / ESC)";

        BuildSchoolTabs(innerBg.transform);

        GameObject hintObj = CreateCenteredChild("HintText", innerBg.transform, new Vector2(760, 22), new Vector2(0, 185));
        hintTxt = hintObj.AddComponent(typeof(Text)) as Text;
        hintTxt.font = defaultFont;
        hintTxt.fontSize = 12;
        hintTxt.alignment = TextAnchor.MiddleCenter;
        hintTxt.color = new Color(0.8f, 0.85f, 0.95f, 0.85f);

        GameObject containerObj = CreateCenteredChild("EntriesContainer", innerBg.transform, new Vector2(760, 420), new Vector2(0, -45));
        entriesContainer = containerObj.transform;

        tooltipPanel = CreateCenteredChild("SpellTooltip_Panel", canvasObj.transform, new Vector2(320, 125), Vector2.zero);
        Image ttBorder = tooltipPanel.AddComponent(typeof(Image)) as Image;
        ttBorder.sprite = whiteSprite;
        ttBorder.color = new Color(0.85f, 0.78f, 0.55f, 0.95f);

        GameObject ttBg = CreateCenteredChild("TooltipInner", tooltipPanel.transform, new Vector2(316, 121), Vector2.zero);
        Image ttBgImg = ttBg.AddComponent(typeof(Image)) as Image;
        ttBgImg.sprite = whiteSprite;
        ttBgImg.color = new Color(0.05f, 0.06f, 0.09f, 0.98f);

        GameObject ttTitle = CreateCenteredChild("TooltipTitle", ttBg.transform, new Vector2(296, 24), new Vector2(0, 42));
        tooltipTitleTxt = ttTitle.AddComponent(typeof(Text)) as Text;
        tooltipTitleTxt.font = defaultFont;
        tooltipTitleTxt.fontSize = 14;
        tooltipTitleTxt.fontStyle = FontStyle.Bold;
        tooltipTitleTxt.alignment = TextAnchor.MiddleLeft;
        tooltipTitleTxt.color = new Color(1f, 0.9f, 0.55f, 1f);

        GameObject ttDesc = CreateCenteredChild("TooltipDesc", ttBg.transform, new Vector2(296, 78), new Vector2(0, -12));
        tooltipDescTxt = ttDesc.AddComponent(typeof(Text)) as Text;
        tooltipDescTxt.font = defaultFont;
        tooltipDescTxt.fontSize = 12;
        tooltipDescTxt.alignment = TextAnchor.UpperLeft;
        tooltipDescTxt.color = new Color(0.9f, 0.92f, 0.96f, 1f);

        tooltipPanel.SetActive(false);
    }

    void BuildSchoolTabs(Transform parent)
    {
        SpellSchool[] schools = new SpellSchool[]
        {
            SpellSchool.Destruction,
            SpellSchool.Restoration,
            SpellSchool.Illusion,
            SpellSchool.Curses,
            SpellSchool.Protection,
            SpellSchool.SpaceAndWard
        };

        string[] labels = new string[] { "ZNISZCZENIE", "LECZENIE", "ILUZJA", "KLATWY", "OCHRONA", "PRZESTRZEN" };
        schoolTabRects = new RectTransform[schools.Length];
        schoolTabImages = new Image[schools.Length];
        schoolTabTexts = new Text[schools.Length];

        float tabW = 122f;
        float gap = 5f;
        float startX = -((schools.Length * (tabW + gap)) - gap) * 0.5f + tabW * 0.5f;

        for (int i = 0; i < schools.Length; i++)
        {
            float posX = startX + i * (tabW + gap);
            GameObject tabObj = CreateCenteredChild("Tab_" + labels[i], parent, new Vector2(tabW, 30), new Vector2(posX, 218));
            schoolTabRects[i] = tabObj.GetComponent(typeof(RectTransform)) as RectTransform;

            Image img = tabObj.AddComponent(typeof(Image)) as Image;
            img.sprite = whiteSprite;
            schoolTabImages[i] = img;

            GameObject txtObj = CreateCenteredChild("Label", tabObj.transform, new Vector2(tabW - 4, 28), Vector2.zero);
            Text txt = txtObj.AddComponent(typeof(Text)) as Text;
            txt.font = defaultFont;
            txt.fontSize = 11;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = labels[i];
            schoolTabTexts[i] = txt;
        }
    }

    void SelectSchoolTab(SpellSchool school)
    {
        selectedSchool = school;
        RefreshSpellList();
    }

    void UpdateTabVisuals()
    {
        SpellSchool[] schools = new SpellSchool[]
        {
            SpellSchool.Destruction,
            SpellSchool.Restoration,
            SpellSchool.Illusion,
            SpellSchool.Curses,
            SpellSchool.Protection,
            SpellSchool.SpaceAndWard
        };

        for (int i = 0; i < schools.Length; i++)
        {
            bool active = (schools[i] == selectedSchool);
            if (schoolTabImages[i] != null)
            {
                schoolTabImages[i].color = active ? new Color(0.75f, 0.62f, 0.28f, 0.95f) : new Color(0.15f, 0.16f, 0.22f, 0.9f);
            }
            if (schoolTabTexts[i] != null)
            {
                schoolTabTexts[i].color = active ? Color.black : new Color(0.85f, 0.85f, 0.9f, 0.9f);
            }
        }
    }

    public void RefreshSpellList()
    {
if (entriesContainer == null || spellBook == null || spellBook.knownSpells == null) return;
        UpdateTabVisuals();
        if (hintTxt != null)
        {
            bool showQE = spellBook.HasAnyTierThreeSpell();
            hintTxt.text = showQE
            ? "Tier I: Zywioly | Tier II (31+): Runy PPM | Tier III (61+): Najedz i nacisnij [Q] lub [E]"
            : "Splatania zywiolow zachowuja scisla kolejnosc | Runy odkrywaja sie od 31. poziomu zaklecia";
        }
        rowRects.Clear();
        rowImages.Clear();
        rowSpellIndices.Clear();
        for (int i = entriesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(entriesContainer.GetChild(i).gameObject);
        }
        float rowHeight = 84f;
        float rowSpacing = 10f;
        float startY = 160f;
        int visibleCount = 0;
        for (int i = 0; i < spellBook.knownSpells.Length; i++)
        {
            SpellData spell = spellBook.knownSpells[i];
            if (spell == null || !spell.isUnlocked || spell.school != selectedSchool) continue;
            float posY = startY - visibleCount * (rowHeight + rowSpacing);
            CreateSpellRow(spell, i, posY, rowHeight);
            visibleCount++;
        }
        if (visibleCount == 0)
        {
            GameObject emptyObj = CreateCenteredChild("EmptySchoolInfo", entriesContainer, new Vector2(600, 40), new Vector2(0, 40));
            Text emptyTxt = emptyObj.AddComponent(typeof(Text)) as Text;
            emptyTxt.font = defaultFont;
            emptyTxt.fontSize = 15;
            emptyTxt.alignment = TextAnchor.MiddleCenter;
            emptyTxt.color = new Color(0.65f, 0.68f, 0.78f, 0.8f);
            emptyTxt.text = "Nie poznales jeszcze zadnego zaklecia z tej szkoly magii.";
        }
    }
    void CreateSpellRow(SpellData spell, int spellIndex, float posY, float height)
    {
        GameObject rowObj = CreateCenteredChild("SpellRow_" + spell.spellName, entriesContainer, new Vector2(740, height), new Vector2(0, posY));
        RectTransform rowRect = rowObj.GetComponent(typeof(RectTransform)) as RectTransform;
        Image rowBg = rowObj.AddComponent(typeof(Image)) as Image;
        rowBg.sprite = whiteSprite;
        rowBg.color = new Color(0.12f, 0.13f, 0.18f, 0.9f);
        rowRects.Add(rowRect);
        rowImages.Add(rowBg);
        rowSpellIndices.Add(spellIndex);
        GameObject accent = CreateCenteredChild("Accent", rowObj.transform, new Vector2(6, height), new Vector2(-367, 0));
        Image accentImg = accent.AddComponent(typeof(Image)) as Image;
        accentImg.sprite = whiteSprite;
        accentImg.color = spell.spellColor;
        GameObject nameObj = CreateCenteredChild("SpellName", rowObj.transform, new Vector2(440, 28), new Vector2(-130, 19));
        Text nameTxt = nameObj.AddComponent(typeof(Text)) as Text;
        nameTxt.font = defaultFont;
        nameTxt.fontSize = 17;
        nameTxt.fontStyle = FontStyle.Bold;
        nameTxt.alignment = TextAnchor.MiddleLeft;
        nameTxt.color = Color.Lerp(spell.spellColor, Color.white, 0.6f);
        string equippedBadge = "";
        if (spell.CanCastByQuickSlot)
        {
            if (spellBook.equippedSpellIndexQ == spellIndex) equippedBadge += " [Q]";
            if (spellBook.equippedSpellIndexE == spellIndex) equippedBadge += " [E]";
        }
        nameTxt.text = spell.spellName.ToUpper() + "  (Tier " + spell.CurrentTierRoman + " | Poz. " + spell.currentLevel + "/99)" + equippedBadge;
        GameObject costObj = CreateCenteredChild("FocusCost", rowObj.transform, new Vector2(160, 28), new Vector2(148, 19));
        Text costTxt = costObj.AddComponent(typeof(Text)) as Text;
        costTxt.font = defaultFont;
        costTxt.fontSize = 13;
        costTxt.alignment = TextAnchor.MiddleRight;
        costTxt.color = new Color(0.45f, 0.8f, 1f, 0.95f);
        costTxt.text = "Koszt: " + spell.GetEffectiveFocusCost().ToString("F1") + " | CD: " + spell.GetEffectiveCooldown().ToString("F1") + "s";
        if (spell.recipeElementIndices != null && spell.recipeElementIndices.Length > 0)
        {
            float orbSize = 18f;
            float orbGap = 6f;
            float startOrbX = -340f;
            string[] recipeSteps = new string[spell.recipeElementIndices.Length];
            for (int r = 0; r < spell.recipeElementIndices.Length; r++)
            {
                int elemIdx = spell.recipeElementIndices[r];
                ElementData elem = spellBook.baseElements[elemIdx];
                float orbX = startOrbX + r * (orbSize + orbGap);
                GameObject orb = CreateCenteredChild("Orb_" + r, rowObj.transform, new Vector2(orbSize, orbSize), new Vector2(orbX, -16));
                Image orbImg = orb.AddComponent(typeof(Image)) as Image;
                orbImg.sprite = circleSprite;
                orbImg.color = elem.elementColor;
                recipeSteps[r] = "[" + (elemIdx + 1) + "] " + elem.elementName;
            }
            float textOffsetX = startOrbX + spell.recipeElementIndices.Length * (orbSize + orbGap) + 195f;
            GameObject recipeTextObj = CreateCenteredChild("RecipeText", rowObj.transform, new Vector2(380, 24), new Vector2(textOffsetX, -16));
            Text recipeTxt = recipeTextObj.AddComponent(typeof(Text)) as Text;
            recipeTxt.font = defaultFont;
            recipeTxt.fontSize = 13;
            recipeTxt.alignment = TextAnchor.MiddleLeft;
            recipeTxt.color = new Color(0.85f, 0.85f, 0.9f, 0.9f);
            recipeTxt.text = string.Join(" -> ", recipeSteps) + "  (" + spell.currentLevelCasts + "/" + spell.RequiredCastsForNextLevel + ")";
        }
        BuildRuneDiagramBox(rowObj.transform, spell, new Vector2(304, 0));
    }
    void BuildRuneDiagramBox(Transform rowParent, SpellData data, Vector2 anchoredPos)
    {
        bool unlocked = (data != null && data.CanCastByRune);
        GameObject boxBorder = CreateCenteredChild("RuneDiagramBox", rowParent, new Vector2(96, 68), anchoredPos);
        Image borderImg = boxBorder.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = whiteSprite;
        borderImg.color = unlocked ? new Color(0.85f, 0.78f, 0.55f, 0.75f) : new Color(0.35f, 0.35f, 0.4f, 0.35f);
        GameObject boxBg = CreateCenteredChild("BoxInner", boxBorder.transform, new Vector2(92, 64), Vector2.zero);
        Image bgImg = boxBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.06f, 0.07f, 0.1f, 0.95f);
        if (!unlocked) return;
        Color runeColor = new Color(0.45f, 0.85f, 1f, 0.95f);
        string pattern = !string.IsNullOrEmpty(data.runePatternId) ? data.runePatternId : data.spellName;
        if (pattern == "Okrag" || data.spellName == "Blink")
        {
            GameObject ringObj = CreateCenteredChild("CircleRuneIcon", boxBg.transform, new Vector2(32, 32), new Vector2(0, 8));
            Image ringImg = ringObj.AddComponent(typeof(Image)) as Image;
            ringImg.sprite = ringSprite;
            ringImg.color = runeColor;
            CreateRuneCaption(boxBg.transform, "Okrag");
        }
        else if (pattern == "W prawo" || data.spellName == "Platforma")
        {
            GameObject lineObj = CreateCenteredChild("LineRuneIcon", boxBg.transform, new Vector2(44, 4), new Vector2(-2, 8));
            Image lineImg = lineObj.AddComponent(typeof(Image)) as Image;
            lineImg.sprite = whiteSprite;
            lineImg.color = runeColor;
            CreateRuneCaption(boxBg.transform, "W prawo");
        }
        else if (pattern == "Trojkat" || data.spellName == "Kula Ognia")
        {
            GameObject botSide = CreateCenteredChild("TriBot", boxBg.transform, new Vector2(30, 3.5f), new Vector2(0, 4));
            Image botImg = botSide.AddComponent(typeof(Image)) as Image;
            botImg.sprite = whiteSprite;
            botImg.color = runeColor;
            CreateRuneCaption(boxBg.transform, "Trojkat");
        }
        else if (pattern == "W dol" || data.spellName == "Lodowa Tarcza")
        {
            GameObject vLine = CreateCenteredChild("VertLine", boxBg.transform, new Vector2(4, 32), new Vector2(0, 9));
            Image vImg = vLine.AddComponent(typeof(Image)) as Image;
            vImg.sprite = whiteSprite;
            vImg.color = runeColor;
            CreateRuneCaption(boxBg.transform, "W dol");
        }
    }
    void CreateRuneCaption(Transform parent, string caption, float posY = -20f)
    {
        GameObject capObj = CreateCenteredChild("RuneCaption", parent, new Vector2(86, 18), new Vector2(0, posY));
        Text capTxt = capObj.AddComponent(typeof(Text)) as Text;
        capTxt.font = defaultFont;
        capTxt.fontSize = 10;
        capTxt.alignment = TextAnchor.MiddleCenter;
        capTxt.color = new Color(0.85f, 0.85f, 0.9f, 0.8f);
        capTxt.text = caption;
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