using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Color = UnityEngine.Color;

public class GameMenuUI : MonoBehaviour {
    private GameObject menuCanvasObj;
    private GameObject mainButtonsPanel;
    private GameObject controlsPanel;

    private RectTransform newGameBtnRect;
    private Image newGameBtnImg;

    private RectTransform controlsBtnRect;
    private Image controlsBtnImg;

    private RectTransform quitBtnRect;
    private Image quitBtnImg;

    private RectTransform backBtnRect;
    private Image backBtnImg;

    private SpellBookUI spellBookUI;
    private BottomRightTabsUI bottomRightTabsUI;
    private MageController mageController;
    private Font defaultFont;
    private Sprite whiteSprite;

    private bool isMenuOpen = false;
    private bool isControlsOpen = false;

    public bool IsMenuOpen => isMenuOpen;

    void Start()
    {
        spellBookUI = GetComponent(typeof(SpellBookUI)) as SpellBookUI;
        bottomRightTabsUI = GetComponent(typeof(BottomRightTabsUI)) as BottomRightTabsUI;
        mageController = GetComponent(typeof(MageController)) as MageController;
        defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        CreateWhiteSprite();
        BuildMenuCanvas();

        mainButtonsPanel.SetActive(false);
        controlsPanel.SetActive(false);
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
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Priorytet 1: Jesli otwarta jest Ksiega (P), Ekwipunek (I) lub Karta Maga (K), ESC zamyka okno
            if (spellBookUI != null && spellBookUI.IsOpen)
            {
                spellBookUI.CloseBook();
                return;
            }
            if (bottomRightTabsUI != null && bottomRightTabsUI.IsAnySubPanelOpen)
            {
                bottomRightTabsUI.CloseSubPanels(true);
                return;
            }

            // Priorytet 2: Jesli otwarta jest zakladka Kontroler, ESC cofa do glownego menu
            if (isMenuOpen && isControlsOpen)
            {
                ShowMainButtonsPanel();
                return;
            }

            // Priorytet 3: Otworz lub zamknij menu
            SetMenuState(!isMenuOpen);
            return;
        }

        if (isMenuOpen)
        {
            HandleMenuMouseInteraction();
        }
    }

    void ShowMainButtonsPanel()
    {
        isControlsOpen = false;
        mainButtonsPanel.SetActive(true);
        controlsPanel.SetActive(false);
    }

    void ShowControlsPanel()
    {
        isControlsOpen = true;
        mainButtonsPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    void HandleMenuMouseInteraction()
    {
        Vector2 mousePos = Input.mousePosition;

        if (!isControlsOpen)
        {
            bool hoverNewGame = RectTransformUtility.RectangleContainsScreenPoint(newGameBtnRect, mousePos, null);
            bool hoverControls = RectTransformUtility.RectangleContainsScreenPoint(controlsBtnRect, mousePos, null);
            bool hoverQuit = RectTransformUtility.RectangleContainsScreenPoint(quitBtnRect, mousePos, null);

            newGameBtnImg.color = hoverNewGame
                ? new Color(0.28f, 0.26f, 0.18f, 0.85f)
                : new Color(0.08f, 0.1f, 0.14f, 0.55f);

            controlsBtnImg.color = hoverControls
                ? new Color(0.22f, 0.26f, 0.34f, 0.85f)
                : new Color(0.08f, 0.1f, 0.14f, 0.55f);

            quitBtnImg.color = hoverQuit
                ? new Color(0.32f, 0.14f, 0.14f, 0.85f)
                : new Color(0.08f, 0.1f, 0.14f, 0.55f);

            if (Input.GetMouseButtonDown(0))
            {
                if (hoverNewGame)
                {
                    OnNewGameClicked();
                }
                else if (hoverControls)
                {
                    ShowControlsPanel();
                }
                else if (hoverQuit)
                {
                    OnQuitGameClicked();
                }
            }
        }
        else
        {
            bool hoverBack = RectTransformUtility.RectangleContainsScreenPoint(backBtnRect, mousePos, null);

            backBtnImg.color = hoverBack
                ? new Color(0.28f, 0.26f, 0.18f, 0.88f)
                : new Color(0.08f, 0.1f, 0.14f, 0.65f);

            if (Input.GetMouseButtonDown(0) && hoverBack)
            {
                ShowMainButtonsPanel();
            }
        }
    }

    public void SetMenuState(bool open)
    {
        isMenuOpen = open;
        isControlsOpen = false;

        if (isMenuOpen)
        {
            ShowMainButtonsPanel();
        }
        else
        {
            mainButtonsPanel.SetActive(false);
            controlsPanel.SetActive(false);
        }

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(isMenuOpen);
        }
    }

    void BuildMenuCanvas()
    {
        menuCanvasObj = new GameObject("GameMenu_Canvas");
        Canvas canvas = menuCanvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = menuCanvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        mainButtonsPanel = CreateCenteredChild("MainButtonsPanel", menuCanvasObj.transform, new Vector2(360, 290), Vector2.zero);

        GameObject titleObj = CreateCenteredChild("MenuTitle", mainButtonsPanel.transform, new Vector2(340, 40), new Vector2(0, 110));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 23;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.94f, 0.75f, 0.92f);
        titleTxt.text = "ARCANE SANCTUM";

        CreateTranslucentButton("NewGame_Button", mainButtonsPanel.transform, "NOWA GRA", new Vector2(0, 48), out newGameBtnRect, out newGameBtnImg);
        CreateTranslucentButton("Controls_Button", mainButtonsPanel.transform, "KONTROLER", new Vector2(0, -18), out controlsBtnRect, out controlsBtnImg);
        CreateTranslucentButton("QuitGame_Button", mainButtonsPanel.transform, "WYJDZ Z GRY", new Vector2(0, -84), out quitBtnRect, out quitBtnImg);

        BuildControlsSubPanel();
    }

    void BuildControlsSubPanel()
    {
        controlsPanel = CreateCenteredChild("ControlsPanel", menuCanvasObj.transform, new Vector2(700, 610), new Vector2(0, 15));

        Image panelBorder = controlsPanel.AddComponent(typeof(Image)) as Image;
        panelBorder.sprite = whiteSprite;
        panelBorder.color = new Color(0.85f, 0.78f, 0.55f, 0.65f);

        GameObject innerBg = CreateCenteredChild("ControlsInnerBG", controlsPanel.transform, new Vector2(694, 604), Vector2.zero);
        Image bgImg = innerBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = whiteSprite;
        bgImg.color = new Color(0.06f, 0.07f, 0.1f, 0.78f);

        GameObject headerObj = CreateCenteredChild("ControlsHeader", innerBg.transform, new Vector2(640, 38), new Vector2(0, 265));
        Text headerTxt = headerObj.AddComponent(typeof(Text)) as Text;
        headerTxt.font = defaultFont;
        headerTxt.fontSize = 22;
        headerTxt.fontStyle = FontStyle.Bold;
        headerTxt.alignment = TextAnchor.MiddleCenter;
        headerTxt.color = new Color(1f, 0.92f, 0.65f, 0.98f);
        headerTxt.text = "STEROWANIE I MECHANIKI MAGA";

        GameObject divider = CreateCenteredChild("Divider", innerBg.transform, new Vector2(630, 2), new Vector2(0, 239));
        Image divImg = divider.AddComponent(typeof(Image)) as Image;
        divImg.sprite = whiteSprite;
        divImg.color = new Color(0.85f, 0.78f, 0.55f, 0.45f);

        string[] keys = new string[]
        {
            "W, A, S, D",
            "Mysz / Kolko myszy",
            "1 - 6",
            "LPM (Lewy przycisk)",
            "Spacja / SPM",
            "PPM (Przytrzymaj)",
            "Q / E",
            "Lewy Shift",
            "I / P / K",
            "B",
            "H",
            "ESC"
        };

        string[] descriptions = new string[]
        {
            "Ruch postaci po swiecie",
            "Rozgladanie sie oraz plynny zoom kamery (FPP <-> TPP)",
            "Dodanie zywiolu do kolejki splatania (maksymalnie 5)",
            "Wyzwolenie splecionego zaklecia z kolejki",
            "Wyczyszczenie kolejki wybranych zywiolow do zera",
            "Rysowanie runy zaklecia w locie (np. Okrag, Linia w prawo)",
            "Natychmiastowe rzucenie zaklec z bocznych rombow",
            "Glebokie Skupienie (czarno-bialy obraz, spowolnienie czasu 15s)",
            "Zakladki: Ekwipunek [I], Ksiega Zaklec [P], Stan Maga [K]",
            "Nauka w Bibliotece (przelamanie progow poziomu 3, 6, 8)",
            "Testowe uzupelnienie fiolek przetrwania (Zmeczenie, Glod, Pragnienie)",
            "Zamkniecie okna / Otwarcie lub zamkniecie menu gry"
        };

        float startY = 208f;
        float rowStep = 33f;

        for (int i = 0; i < keys.Length; i++)
        {
            float yPos = startY - i * rowStep;

            GameObject keyObj = CreateCenteredChild($"Key_{i}", innerBg.transform, new Vector2(210, 26), new Vector2(-205, yPos));
            Text keyTxt = keyObj.AddComponent(typeof(Text)) as Text;
            keyTxt.font = defaultFont;
            keyTxt.fontSize = 14;
            keyTxt.fontStyle = FontStyle.Bold;
            keyTxt.alignment = TextAnchor.MiddleLeft;
keyTxt.color = new Color(1f, 0.9f, 0.55f, 0.98f);
            keyTxt.text = keys[i];
            GameObject descObj = CreateCenteredChild($"Desc_{i}", innerBg.transform, new Vector2(430, 26), new Vector2(115, yPos));
            Text descTxt = descObj.AddComponent(typeof(Text)) as Text;
            descTxt.font = defaultFont;
            descTxt.fontSize = 14;
            descTxt.alignment = TextAnchor.MiddleLeft;
            descTxt.color = new Color(0.92f, 0.93f, 0.96f, 0.95f);
            descTxt.text = descriptions[i];
        }
        CreateTranslucentButton("Back_Button", innerBg.transform, "POWROT", new Vector2(0, -256), out backBtnRect, out backBtnImg);
    }
    void CreateTranslucentButton(string name, Transform parent, string label, Vector2 anchoredPos, out RectTransform btnRect, out Image btnImg)
    {
        GameObject btnObj = CreateCenteredChild(name, parent, new Vector2(280, 50), anchoredPos);
        btnRect = btnObj.GetComponent(typeof(RectTransform)) as RectTransform;
        btnImg = btnObj.AddComponent(typeof(Image)) as Image;
        btnImg.sprite = whiteSprite;
        btnImg.color = new Color(0.08f, 0.1f, 0.14f, 0.55f);
        Outline outline = btnObj.AddComponent(typeof(Outline)) as Outline;
        outline.effectColor = new Color(0.85f, 0.78f, 0.55f, 0.55f);
        outline.effectDistance = new Vector2(1.5f, 1.5f);
        GameObject txtObj = CreateCenteredChild("Label", btnObj.transform, new Vector2(260, 42), Vector2.zero);
        Text txt = txtObj.AddComponent(typeof(Text)) as Text;
        txt.font = defaultFont;
        txt.fontSize = 18;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1f, 1f, 1f, 0.94f);
        txt.text = label;
    }
    public void OnNewGameClicked()
    {
        Debug.Log("[MENU] Resetowanie sceny (Nowa Gra)...");
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
    public void OnQuitGameClicked()
    {
        Debug.Log("[MENU] Zamykanie gry...");
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
Application.Quit();
#endif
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