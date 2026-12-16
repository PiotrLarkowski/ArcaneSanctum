using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(SpellBook))]
public class SpellBookUI : MonoBehaviour {
    [Header("Ustawienia Ksiegi Czarow")]
    public KeyCode toggleKey = KeyCode.P;

    private SpellBook spellBook;
    private GameObject bookPanel;
    private Transform entriesContainer;
    private Font defaultFont;
    private Sprite whiteSprite;
    private Sprite circleSprite;
    private bool isOpen = false;

    public bool IsOpen => isOpen;

    public void CloseBook()
    {
        isOpen = false;
        if (bookPanel != null) bookPanel.SetActive(false);
    }

    void Start()
    {
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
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
            isOpen = !isOpen;
            if (isOpen)
            {
                RefreshSpellList();
            }
            bookPanel.SetActive(isOpen);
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

    void BuildSpellBookCanvas()
    {
        GameObject canvasObj = new GameObject("SpellBook_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Glowny panel ksiegi na srodku ekranu
        bookPanel = CreateCenteredChild("SpellBook_Panel", canvasObj.transform, new Vector2(680, 520), new Vector2(0, 30));
        Image panelBorder = bookPanel.AddComponent(typeof(Image)) as Image;
        panelBorder.sprite = whiteSprite;
        panelBorder.color = new Color(0.85f, 0.78f, 0.55f, 0.9f);

        GameObject innerBg = CreateCenteredChild("InnerBackground", bookPanel.transform, new Vector2(674, 514), Vector2.zero);
        Image bgImg = innerBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.07f, 0.08f, 0.11f, 0.94f);

        // Naglowek ksiegi
        GameObject titleObj = CreateCenteredChild("TitleText", innerBg.transform, new Vector2(620, 42), new Vector2(0, 220));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 24;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.92f, 0.65f, 1f);
        titleTxt.text = "KSIEGA ZAKLEC (KLAWISZ P - ZAMKNIJ)";

        // Linia oddzielajaca naglowek
        GameObject divider = CreateCenteredChild("Divider", innerBg.transform, new Vector2(620, 2), new Vector2(0, 192));
        Image divImg = divider.AddComponent(typeof(Image)) as Image;
        divImg.sprite = whiteSprite;
        divImg.color = new Color(0.85f, 0.78f, 0.55f, 0.4f);

        // Kontener na wiersze zaklec
        GameObject containerObj = CreateCenteredChild("EntriesContainer", innerBg.transform, new Vector2(630, 410), new Vector2(0, -25));
        entriesContainer = containerObj.transform;
    }

    public void RefreshSpellList()
    {
        if (entriesContainer == null || spellBook == null || spellBook.knownSpells == null) return;

        // Czyscimy poprzednie wpisy przed odswiezeniem
        for (int i = entriesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(entriesContainer.GetChild(i).gameObject);
        }

        float rowHeight = 76f;
        float rowSpacing = 10f;
        float startY = 165f;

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
        GameObject rowObj = CreateCenteredChild($"SpellRow_{spell.spellName}", entriesContainer, new Vector2(620, height), new Vector2(0, posY));
        Image rowBg = rowObj.AddComponent(typeof(Image)) as Image;
        rowBg.sprite = whiteSprite;
        rowBg.color = new Color(0.12f, 0.13f, 0.18f, 0.9f);

        // Kolorowy pasek boczny zaklecia
        GameObject accent = CreateCenteredChild("Accent", rowObj.transform, new Vector2(6, height), new Vector2(-307, 0));
        Image accentImg = accent.AddComponent(typeof(Image)) as Image;
        accentImg.sprite = whiteSprite;
        accentImg.color = spell.spellColor;

        // Sprawdzamy, czy zaklecie jest przypisane pod Q lub E
        string slotBadge = "";
        if (spellIndex == spellBook.equippedSpellIndexQ) slotBadge = "  [Romb Q]";
        else if (spellIndex == spellBook.equippedSpellIndexE) slotBadge = "  [Romb E]";

        // Nazwa i poziom zaklecia
        GameObject nameObj = CreateCenteredChild("SpellName", rowObj.transform, new Vector2(360, 28), new Vector2(-115, 16));
        Text nameTxt = nameObj.AddComponent(typeof(Text)) as Text;
        nameTxt.font = defaultFont;
        nameTxt.fontSize = 18;
        nameTxt.fontStyle = FontStyle.Bold;
        nameTxt.alignment = TextAnchor.MiddleLeft;
        nameTxt.color = Color.Lerp(spell.spellColor, Color.white, 0.6f);
        nameTxt.text = $"{spell.spellName.ToUpper()}  (Poz. {spell.currentLevel}/9){slotBadge}";

        // Koszt Skupienia po prawej stronie
        GameObject costObj = CreateCenteredChild("FocusCost", rowObj.transform, new Vector2(180, 28), new Vector2(205, 16));
        Text costTxt = costObj.AddComponent(typeof(Text)) as Text;
        costTxt.font = defaultFont;
        costTxt.fontSize = 14;
        costTxt.alignment = TextAnchor.MiddleRight;
        costTxt.color = new Color(0.45f, 0.8f, 1f, 0.95f);
        costTxt.text = $"Skupienie: {spell.GetEffectiveFocusCost():F0}";

        // Wizualna receptura: kolorowe kulki + opis klawiszy
        if (spell.recipeElementIndices != null && spell.recipeElementIndices.Length > 0)
        {
            float orbSize = 18f;
            float orbGap = 6f;
            float startOrbX = -285f;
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
