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
    private Font defaultFont;
    private Sprite whiteSprite;
    private Sprite circleSprite;
    private Sprite ringSprite;
    private bool isOpen = false;

    private ArrayList rowRects = new ArrayList();
    private ArrayList rowImages = new ArrayList();
    private ArrayList rowSpellIndices = new ArrayList();

    public bool IsOpen => isOpen;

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
            if (isOpen)
            {
                CloseBook();
            }
            else
            {
                OpenBook();
            }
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
            if (Input.GetKeyDown(KeyCode.Q))
            {
                spellBook.equippedSpellIndexQ = hoveredSpellIndex;
                Debug.Log($"[KSIEGA] Przypisano '{spellBook.knownSpells[hoveredSpellIndex].spellName}' pod klawisz Q.");
                RefreshSpellList();
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                spellBook.equippedSpellIndexE = hoveredSpellIndex;
                Debug.Log($"[KSIEGA] Przypisano '{spellBook.knownSpells[hoveredSpellIndex].spellName}' pod klawisz E.");
                RefreshSpellList();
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
                else
                {
                    circleTex.SetPixel(x, y, Color.clear);
                }

                if (dist <= radius && dist >= innerRingRadius)
                {
                    ringTex.SetPixel(x, y, Color.white);
                }
                else
                {
                    ringTex.SetPixel(x, y, Color.clear);
                }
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

        bookPanel = CreateCenteredChild("SpellBook_Panel", canvasObj.transform, new Vector2(760, 540), new Vector2(0, 30));
        Image panelBorder = bookPanel.AddComponent(typeof(Image)) as Image;
        panelBorder.sprite = whiteSprite;
        panelBorder.color = new Color(0.85f, 0.78f, 0.55f, 0.9f);

        GameObject innerBg = CreateCenteredChild("InnerBackground", bookPanel.transform, new Vector2(754, 534), Vector2.zero);
        Image bgImg = innerBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.07f, 0.08f, 0.11f, 0.94f);

        GameObject titleObj = CreateCenteredChild("TitleText", innerBg.transform, new Vector2(700, 36), new Vector2(0, 232));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 23;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.92f, 0.65f, 1f);
        titleTxt.text = "KSIEGA ZAKLEC (P / ESC - ZAMKNIJ)";

        GameObject hintObj = CreateCenteredChild("HintText", innerBg.transform, new Vector2(700, 24), new Vector2(0, 205));
        Text hintTxt = hintObj.AddComponent(typeof(Text)) as Text;
        hintTxt.font = defaultFont;
        hintTxt.fontSize = 13;
        hintTxt.alignment = TextAnchor.MiddleCenter;
        hintTxt.color = new Color(0.8f, 0.85f, 0.95f, 0.85f);
        hintTxt.text = "Najedz kursorem na zaklecie i wcisnij [Q] lub [E], aby przypisac je do rombu";

        GameObject divider = CreateCenteredChild("Divider", innerBg.transform, new Vector2(700, 2), new Vector2(0, 186));
        Image divImg = divider.AddComponent(typeof(Image)) as Image;
        divImg.sprite = whiteSprite;
        divImg.color = new Color(0.85f, 0.78f, 0.55f, 0.4f);

        GameObject containerObj = CreateCenteredChild("EntriesContainer", innerBg.transform, new Vector2(710, 410), new Vector2(0, -32));
        entriesContainer = containerObj.transform;
    }

    public void RefreshSpellList()
    {
        if (entriesContainer == null || spellBook == null || spellBook.knownSpells == null) return;

        rowRects.Clear();
        rowImages.Clear();
        rowSpellIndices.Clear();

        for (int i = entriesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(entriesContainer.GetChild(i).gameObject);
        }

        float rowHeight = 82f;
        float rowSpacing = 10f;
        float startY = 160f;

        for (int i = 0; i < spellBook.knownSpells.Length; i++)
        {
            SpellData spell = spellBook.knownSpells[i];
            if (spell == null) continue;

            float posY = startY - i * (rowHeight + rowSpacing);
            CreateSpellRow(spell, i, posY, rowHeight);
        }
    }

    void CreateSpellRow(SpellData spell, int spellIndex, float posY, float height)
    {
        GameObject rowObj = CreateCenteredChild($"SpellRow_{spell.spellName}", entriesContainer, new Vector2(700, height), new Vector2(0, posY));
        RectTransform rowRect = rowObj.GetComponent(typeof(RectTransform)) as RectTransform;
        Image rowBg = rowObj.AddComponent(typeof(Image)) as Image;
        rowBg.sprite = whiteSprite;
        rowBg.color = new Color(0.12f, 0.13f, 0.18f, 0.9f);

        rowRects.Add(rowRect);
        rowImages.Add(rowBg);
        rowSpellIndices.Add(spellIndex);

        GameObject accent = CreateCenteredChild("Accent", rowObj.transform, new Vector2(6, height), new Vector2(-347, 0));
        Image accentImg = accent.AddComponent(typeof(Image)) as Image;
        accentImg.sprite = whiteSprite;
        accentImg.color = spell.spellColor;

        GameObject nameObj = CreateCenteredChild("SpellName", rowObj.transform, new Vector2(360, 28), new Vector2(-150, 18));
        Text nameTxt = nameObj.AddComponent(typeof(Text)) as Text;
        nameTxt.font = defaultFont;
        nameTxt.fontSize = 18;
        nameTxt.fontStyle = FontStyle.Bold;
        nameTxt.alignment = TextAnchor.MiddleLeft;
        nameTxt.color = Color.Lerp(spell.spellColor, Color.white, 0.6f);
        nameTxt.text = $"{spell.spellName.ToUpper()}  (Poz. {spell.currentLevel}/9)";


        GameObject costObj = CreateCenteredChild("FocusCost", rowObj.transform, new Vector2(150, 28), new Vector2(145, 18));
        Text costTxt = costObj.AddComponent(typeof(Text)) as Text;
        costTxt.font = defaultFont;
        costTxt.fontSize = 14;
        costTxt.alignment = TextAnchor.MiddleRight;
        costTxt.color = new Color(0.45f, 0.8f, 1f, 0.95f);
        costTxt.text = $"Skupienie: {spell.GetEffectiveFocusCost():F0}";
        if (spell.recipeElementIndices != null && spell.recipeElementIndices.Length > 0)
        {
            float orbSize = 18f;
            float orbGap = 6f;
            float startOrbX = -320f;
            string[] recipeSteps = new string[spell.recipeElementIndices.Length];
            for (int r = 0; r < spell.recipeElementIndices.Length; r++)
            {
                int elemIdx = spell.recipeElementIndices[r];
                ElementData elem = spellBook.baseElements[elemIdx];
                float orbX = startOrbX + r * (orbSize + orbGap);
                GameObject orb = CreateCenteredChild($"Orb_{r}", rowObj.transform, new Vector2(orbSize, orbSize), new Vector2(orbX, -15));
                Image orbImg = orb.AddComponent(typeof(Image)) as Image;
                orbImg.sprite = circleSprite;
                orbImg.color = elem.elementColor;
                recipeSteps[r] = $"[{elemIdx + 1}] {elem.elementName}";
            }
            float textOffsetX = startOrbX + spell.recipeElementIndices.Length * (orbSize + orbGap) + 195f;
            GameObject recipeTextObj = CreateCenteredChild("RecipeText", rowObj.transform, new Vector2(380, 24), new Vector2(textOffsetX, -15));
            Text recipeTxt = recipeTextObj.AddComponent(typeof(Text)) as Text;
            recipeTxt.font = defaultFont;
            recipeTxt.fontSize = 14;
            recipeTxt.alignment = TextAnchor.MiddleLeft;
            recipeTxt.color = new Color(0.85f, 0.85f, 0.9f, 0.9f);
            recipeTxt.text = string.Join(" + ", recipeSteps);
        }
        BuildRuneDiagramBox(rowObj.transform, spell.spellName, new Vector2(292, 0));
    }
    void BuildRuneDiagramBox(Transform rowParent, string spellName, Vector2 anchoredPos)
    {
        GameObject boxBorder = CreateCenteredChild("RuneDiagramBox", rowParent, new Vector2(86, 68), anchoredPos);
        Image borderImg = boxBorder.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = whiteSprite;
        borderImg.color = new Color(0.85f, 0.78f, 0.55f, 0.45f);
        GameObject boxBg = CreateCenteredChild("BoxInner", boxBorder.transform, new Vector2(82, 64), Vector2.zero);
        Image bgImg = boxBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.06f, 0.07f, 0.1f, 0.95f);
        Color runeGold = new Color(0.45f, 0.85f, 1f, 0.95f);
        if (spellName == "Blink")
        {
            GameObject ringObj = CreateCenteredChild("CircleRuneIcon", boxBg.transform, new Vector2(34, 34), new Vector2(0, 7));
            Image ringImg = ringObj.AddComponent(typeof(Image)) as Image;
            ringImg.sprite = ringSprite;
            ringImg.color = runeGold;
            CreateRuneCaption(boxBg.transform, "PPM: Okrag");
        }
        else if (spellName == "Platforma" || spellName == "Magiczna Winda")
        {
            GameObject lineObj = CreateCenteredChild("LineRuneIcon", boxBg.transform, new Vector2(46, 4), new Vector2(-2, 7));
            Image lineImg = lineObj.AddComponent(typeof(Image)) as Image;
            lineImg.sprite = whiteSprite;
            lineImg.color = runeGold;
            GameObject arrowTop = CreateCenteredChild("ArrowTop", boxBg.transform, new Vector2(12, 3.5f), new Vector2(17, 11));
            arrowTop.transform.localRotation = Quaternion.Euler(0f, 0f, -35f);
            Image topImg = arrowTop.AddComponent(typeof(Image)) as Image;
            topImg.sprite = whiteSprite;
            topImg.color = runeGold;
            GameObject arrowBot = CreateCenteredChild("ArrowBot", boxBg.transform, new Vector2(12, 3.5f), new Vector2(17, 3));
            arrowBot.transform.localRotation = Quaternion.Euler(0f, 0f, 35f);
            Image botImg = arrowBot.AddComponent(typeof(Image)) as Image;
            botImg.sprite = whiteSprite;
            botImg.color = runeGold;
            CreateRuneCaption(boxBg.transform, "PPM: W prawo");
        }
        else
        {
            CreateRuneCaption(boxBg.transform, "Brak runy", 0f);
        }
    }
    void CreateRuneCaption(Transform parent, string caption, float posY = -20f)
    {
        GameObject capObj = CreateCenteredChild("RuneCaption", parent, new Vector2(78, 18), new Vector2(0, posY));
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