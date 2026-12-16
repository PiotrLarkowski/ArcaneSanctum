using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(MageStats))]
public class BottomRightTabsUI : MonoBehaviour {
    private MageStats mageStats;
    private MageController mageController;
    private SpellBookUI spellBookUI;

    private GameObject inventoryPanel;
    private GameObject characterPanel;

    // Elementy zakladek w prawym dolnym rogu
    private Image tabI_Border;
    private Image tabP_Border;
    private Image tabK_Border;

    // Dynamiczne teksty w Karcie Maga [K]
    private Text charStatsText;

    private Font defaultFont;
    private Sprite whiteSprite;

    private bool isInventoryOpen = false;
    private bool isCharacterOpen = false;

    public bool IsAnySubPanelOpen => isInventoryOpen || isCharacterOpen;

    void Start()
    {
        mageStats = GetComponent(typeof(MageStats)) as MageStats;
        mageController = GetComponent(typeof(MageController)) as MageController;
        spellBookUI = GetComponent(typeof(SpellBookUI)) as SpellBookUI;
        defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        CreateWhiteSprite();
        BuildTabsAndPanels();

        inventoryPanel.SetActive(false);
        characterPanel.SetActive(false);
    }

    void CreateWhiteSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        // Jesli Ksiega Czarow [P] zostala otwarta klawiszem P, zamknij Ekwipunek i Karte Maga
        if (spellBookUI != null && spellBookUI.IsOpen)
        {
            if (isInventoryOpen || isCharacterOpen)
            {
                isInventoryOpen = false;
                isCharacterOpen = false;
                inventoryPanel.SetActive(false);
                characterPanel.SetActive(false);
            }
        }

        // Nie otwieramy zakladek, gdy wlaczone jest glowne menu pauzy ESC
        GameMenuUI menuUI = GetComponent(typeof(GameMenuUI)) as GameMenuUI;
        bool isPauseMenuOpen = (menuUI != null && menuUI.IsMenuOpen);

        if (!isPauseMenuOpen)
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                ToggleInventory();
            }
            else if (Input.GetKeyDown(KeyCode.K))
            {
                ToggleCharacterSheet();
            }
            else if (Input.GetKeyDown(KeyCode.P))
            {
                // Gdy wcisnieto P, upewniamy sie, ze nasze panele I/K sa schowane
                CloseSubPanels(false);
            }
        }

        if (isCharacterOpen)
        {
            UpdateCharacterStatsDisplay();
        }

        UpdateTabHighlights();
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        isCharacterOpen = false;

        if (isInventoryOpen && spellBookUI != null && spellBookUI.IsOpen)
        {
            spellBookUI.CloseBook();
        }

        inventoryPanel.SetActive(isInventoryOpen);
        characterPanel.SetActive(false);

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(isInventoryOpen);
        }
    }

    public void ToggleCharacterSheet()
    {
        isCharacterOpen = !isCharacterOpen;
        isInventoryOpen = false;

        if (isCharacterOpen && spellBookUI != null && spellBookUI.IsOpen)
        {
            spellBookUI.CloseBook();
        }

        characterPanel.SetActive(isCharacterOpen);
        inventoryPanel.SetActive(false);

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(isCharacterOpen);
        }
    }

    public void CloseSubPanels(bool restoreCursor = true)
    {
        isInventoryOpen = false;
        isCharacterOpen = false;

        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        if (characterPanel != null) characterPanel.SetActive(false);

        if (restoreCursor && mageController != null)
        {
            mageController.SetMenuCursorMode(false);
        }
    }

    void UpdateTabHighlights()
    {
        Color inactiveBorder = new Color(0.85f, 0.78f, 0.55f, 0.4f);
        Color activeBorder = new Color(1f, 0.9f, 0.45f, 1f);

        bool isBookOpen = (spellBookUI != null && spellBookUI.IsOpen);

        if (tabI_Border != null) tabI_Border.color = isInventoryOpen ? activeBorder : inactiveBorder;
        if (tabP_Border != null) tabP_Border.color = isBookOpen ? activeBorder : inactiveBorder;
        if (tabK_Border != null) tabK_Border.color = isCharacterOpen ? activeBorder : inactiveBorder;
    }

    void BuildTabsAndPanels()
    {
        GameObject canvasObj = new GameObject("BottomRightTabs_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 12;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // 1. Trzy karty zakladek w prawym dolnym rogu ekranu
        float cardWidth = 96f;
        float cardHeight = 64f;
        float gap = 10f;
        float baseY = 58f;

        tabI_Border = CreateCornerTabCard(canvasObj.transform, "Tab_Inventory", "I", "EKWIPUNEK", new Vector2(-262f, baseY), new Vector2(cardWidth, cardHeight));
        tabP_Border = CreateCornerTabCard(canvasObj.transform, "Tab_SpellBook", "P", "KSIEGA", new Vector2(-262f + cardWidth + gap, baseY), new Vector2(cardWidth, cardHeight));
        tabK_Border = CreateCornerTabCard(canvasObj.transform, "Tab_Character", "K", "STAN MAGA", new Vector2(-262f + 2f * (cardWidth + gap), baseY), new Vector2(cardWidth, cardHeight));

        // 2. Panel Ekwipunku [I]
        BuildInventoryPanel(canvasObj.transform);

        // 3. Panel Stanu Maga [K]
        BuildCharacterPanel(canvasObj.transform);
    }

    Image CreateCornerTabCard(Transform parent, string name, string keyShortcut, string title, Vector2 anchoredPos, Vector2 size)
    {
        GameObject cardObj = new GameObject(name);
        cardObj.transform.SetParent(parent, false);
        RectTransform rect = cardObj.AddComponent(typeof(RectTransform)) as RectTransform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;

        Image borderImg = cardObj.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = whiteSprite;
        borderImg.color = new Color(0.85f, 0.78f, 0.55f, 0.4f);

        GameObject innerObj = CreateCenteredChild("InnerBG", cardObj.transform, new Vector2(size.x - 4f, size.y - 4f), Vector2.zero);
        Image bgImg = innerObj.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.07f, 0.08f, 0.11f, 0.86f);

        // Skrot klawiszowy u gory karty
        GameObject keyObj = CreateCenteredChild("KeyBadge", innerObj.transform, new Vector2(size.x - 8f, 24f), new Vector2(0f, 12f));
        Text keyTxt = keyObj.AddComponent(typeof(Text)) as Text;
        keyTxt.font = defaultFont;
        keyTxt.fontSize = 16;
        keyTxt.fontStyle = FontStyle.Bold;
        keyTxt.alignment = TextAnchor.MiddleCenter;
        keyTxt.color = new Color(1f, 0.92f, 0.6f, 0.95f);
        keyTxt.text = $"[{keyShortcut}]";

        // Nazwa zakladki na dole karty
        GameObject lblObj = CreateCenteredChild("TabLabel", innerObj.transform, new Vector2(size.x - 6f, 20f), new Vector2(0f, -14f));
        Text lblTxt = lblObj.AddComponent(typeof(Text)) as Text;
        lblTxt.font = defaultFont;
        lblTxt.fontSize = 11;
        lblTxt.fontStyle = FontStyle.Bold;
        lblTxt.alignment = TextAnchor.MiddleCenter;
        lblTxt.color = new Color(0.88f, 0.9f, 0.94f, 0.9f);
        lblTxt.text = title;

        return borderImg;
    }

    void BuildInventoryPanel(Transform parent)
    {
        inventoryPanel = CreateCenteredChild("Inventory_Panel", parent, new Vector2(640, 460), new Vector2(0, 30));
        Image borderImg = inventoryPanel.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = whiteSprite;
        borderImg.color = new Color(0.85f, 0.78f, 0.55f, 0.9f);

        GameObject innerBg = CreateCenteredChild("InnerBG", inventoryPanel.transform, new Vector2(634, 454), Vector2.zero);
        Image bgImg = innerBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.07f, 0.08f, 0.11f, 0.94f);

        GameObject titleObj = CreateCenteredChild("Title", innerBg.transform, new Vector2(580, 38), new Vector2(0, 195));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 22;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.92f, 0.65f, 1f);
        titleTxt.text = "EKWIPUNEK I SAKWA MAGA (I / ESC - ZAMKNIJ)";

        GameObject div = CreateCenteredChild("Divider", innerBg.transform, new Vector2(580, 2), new Vector2(0, 170));
        Image divImg = div.AddComponent(typeof(Image)) as Image;
        divImg.sprite = whiteSprite;
        divImg.color = new Color(0.85f, 0.78f, 0.55f, 0.4f);

        // Lewa kolumna: Zalo¿ony rynsztunek magiczny
        CreateSectionBlock(
            innerBg.transform,
            new Vector2(-150, -15),
            new Vector2(270, 320),
            "ZALOZONE",
            "• Szata Nowicjusza Katedry\n  (Podstawowa ochrona przed zimnem)\n\n• Fokus: Surowy Krysztal Skupienia\n  (Stabilizuje przeplyw zywiolow)\n\n• Obuwie Podrozne\n  (Wygodne do dlugich marszow)"
        );

// Prawa kolumna: Mala sakwa (Kamienie Dostrojenia i Barter)
CreateSectionBlock(
innerBg.transform,
new Vector2(150, -15),
new Vector2(270, 320),
"MALA SAKWA (LIMIT MIEJSCA)",
"• Kamien Dostrojenia: Dziedziniec\n  (Pozwala otworzyc portal powrotny)\n\n• Suszone Ziola Skupienia (x2)\n  (Lekko przyspieszaja regeneracje)\n\n• Buklak Wody Zrodlanej (x1)\n  (Uzupelnia Pragnienie)\n\n• Brak monet - obowiazuje barter"
);
    }
    void BuildCharacterPanel(Transform parent)
    {
        characterPanel = CreateCenteredChild("Character_Panel", parent, new Vector2(580, 440), new Vector2(0, 30));
        Image borderImg = characterPanel.AddComponent(typeof(Image)) as Image;
        borderImg.sprite = whiteSprite;
        borderImg.color = new Color(0.85f, 0.78f, 0.55f, 0.9f);
        GameObject innerBg = CreateCenteredChild("InnerBG", characterPanel.transform, new Vector2(574, 434), Vector2.zero);
        Image bgImg = innerBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.07f, 0.08f, 0.11f, 0.94f);
        GameObject titleObj = CreateCenteredChild("Title", innerBg.transform, new Vector2(520, 38), new Vector2(0, 185));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 22;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.92f, 0.65f, 1f);
        titleTxt.text = "KARTA MAGA I KONDYCJA (K / ESC - ZAMKNIJ)";
        GameObject div = CreateCenteredChild("Divider", innerBg.transform, new Vector2(520, 2), new Vector2(0, 160));
        Image divImg = div.AddComponent(typeof(Image)) as Image;
        divImg.sprite = whiteSprite;
        divImg.color = new Color(0.85f, 0.78f, 0.55f, 0.4f);
        GameObject statsObj = CreateCenteredChild("CharStatsBody", innerBg.transform, new Vector2(500, 310), new Vector2(0, -15));
        charStatsText = statsObj.AddComponent(typeof(Text)) as Text;
        charStatsText.font = defaultFont;
        charStatsText.fontSize = 16;
        charStatsText.lineSpacing = 1.35f;
        charStatsText.alignment = TextAnchor.UpperLeft;
        charStatsText.color = new Color(0.92f, 0.93f, 0.96f, 0.95f);
        UpdateCharacterStatsDisplay();
    }
    void UpdateCharacterStatsDisplay()
    {
        if (charStatsText == null || mageStats == null) return;
        charStatsText.text =
        $"Status: Nowicjusz Uniwersytetu Magii (Akt I)\n" +
        $"Wybrana Katedra: Brak (Wybor po ukonczeniu Akademii)\n\n" +
        $"--- STATYSTYKI PRZETRWANIA I UMYSLU ---\n" +
        $"• Skupienie (Focus): {mageStats.currentFocus:F0} / {mageStats.maxFocus:F0}\n" +
        $"• Zmeczenie (Kondycja): {mageStats.stamina:F0}%\n" +
        $"• Glod (Nasycenie): {mageStats.hunger:F0}%\n" +
        $"• Pragnienie (Nawodnienie): {mageStats.thirst:F0}%\n" +
        $"• Cieplo ciala: {mageStats.warmth:F0}%\n" +
        $"• Przemoczenie szat: {mageStats.wetness:F0}%";
    }
    void CreateSectionBlock(Transform parent, Vector2 anchoredPos, Vector2 size, string header, string body)
    {
        GameObject box = CreateCenteredChild(header, parent, size, anchoredPos);
        Image bg = box.AddComponent(typeof(Image)) as Image;
        bg.sprite = whiteSprite;
        bg.color = new Color(0.11f, 0.12f, 0.17f, 0.92f);
        GameObject hObj = CreateCenteredChild("Header", box.transform, new Vector2(size.x - 20f, 30f), new Vector2(0f, (size.y * 0.5f) - 24f));
        Text hTxt = hObj.AddComponent(typeof(Text)) as Text;
        hTxt.font = defaultFont;
        hTxt.fontSize = 15;
        hTxt.fontStyle = FontStyle.Bold;
        hTxt.alignment = TextAnchor.MiddleLeft;
        hTxt.color = new Color(1f, 0.9f, 0.55f, 1f);
        hTxt.text = header;
        GameObject bObj = CreateCenteredChild("Body", box.transform, new Vector2(size.x - 20f, size.y - 55f), new Vector2(0f, -15f));
        Text bTxt = bObj.AddComponent(typeof(Text)) as Text;
        bTxt.font = defaultFont;
        bTxt.fontSize = 14;
        bTxt.lineSpacing = 1.25f;
        bTxt.alignment = TextAnchor.UpperLeft;
        bTxt.color = new Color(0.88f, 0.9f, 0.94f, 0.92f);
        bTxt.text = body;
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