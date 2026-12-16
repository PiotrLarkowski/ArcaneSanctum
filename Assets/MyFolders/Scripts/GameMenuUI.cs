using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Color = UnityEngine.Color;

public class GameMenuUI : MonoBehaviour {
    private GameObject menuPanel;
    private RectTransform newGameBtnRect;
    private Image newGameBtnImg;
    private RectTransform quitBtnRect;
    private Image quitBtnImg;

    private SpellBookUI spellBookUI;
    private MageController mageController;
    private Font defaultFont;
    private Sprite whiteSprite;
    private bool isMenuOpen = false;

    public bool IsMenuOpen => isMenuOpen;

    void Start()
    {
        spellBookUI = GetComponent(typeof(SpellBookUI)) as SpellBookUI;
        mageController = GetComponent(typeof(MageController)) as MageController;
        defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        CreateWhiteSprite();
        BuildMenuCanvas();

        menuPanel.SetActive(false);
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
            if (spellBookUI != null && spellBookUI.IsOpen)
            {
                spellBookUI.CloseBook();
                return;
            }

            SetMenuState(!isMenuOpen);
            return;
        }

        if (isMenuOpen)
        {
            HandleMenuMouseInteraction();
        }
    }

    void HandleMenuMouseInteraction()
    {
        Vector2 mousePos = Input.mousePosition;

        bool hoverNewGame = RectTransformUtility.RectangleContainsScreenPoint(newGameBtnRect, mousePos, null);
        bool hoverQuit = RectTransformUtility.RectangleContainsScreenPoint(quitBtnRect, mousePos, null);

        // Podswietlenie przyciskow po najechaniu kursorem
        newGameBtnImg.color = hoverNewGame
            ? new Color(0.28f, 0.26f, 0.18f, 0.85f)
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
            else if (hoverQuit)
            {
                OnQuitGameClicked();
            }
        }
    }

    public void SetMenuState(bool open)
    {
        isMenuOpen = open;
        menuPanel.SetActive(isMenuOpen);

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(isMenuOpen);
        }
    }

    void BuildMenuCanvas()
    {
        GameObject canvasObj = new GameObject("GameMenu_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        menuPanel = CreateCenteredChild("MenuPanel", canvasObj.transform, new Vector2(340, 220), Vector2.zero);

        GameObject titleObj = CreateCenteredChild("MenuTitle", menuPanel.transform, new Vector2(320, 40), new Vector2(0, 75));
        Text titleTxt = titleObj.AddComponent(typeof(Text)) as Text;
        titleTxt.font = defaultFont;
        titleTxt.fontSize = 22;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.94f, 0.75f, 0.9f);
        titleTxt.text = "ARCANE SANCTUM";

        CreateTranslucentButton("NewGame_Button", menuPanel.transform, "NOWA GRA", new Vector2(0, 15), out newGameBtnRect, out newGameBtnImg);
        CreateTranslucentButton("QuitGame_Button", menuPanel.transform, "WYJDZ Z GRY", new Vector2(0, -55), out quitBtnRect, out quitBtnImg);
    }

    void CreateTranslucentButton(string name, Transform parent, string label, Vector2 anchoredPos, out RectTransform btnRect, out Image btnImg)
    {
        GameObject btnObj = CreateCenteredChild(name, parent, new Vector2(280, 52), anchoredPos);
        btnRect = btnObj.GetComponent(typeof(RectTransform)) as RectTransform;

        btnImg = btnObj.AddComponent(typeof(Image)) as Image;
        btnImg.sprite = whiteSprite;
        btnImg.color = new Color(0.08f, 0.1f, 0.14f, 0.55f);

        Outline outline = btnObj.AddComponent(typeof(Outline)) as Outline;
        outline.effectColor = new Color(0.85f, 0.78f, 0.55f, 0.55f);
        outline.effectDistance = new Vector2(1.5f, 1.5f);

        GameObject txtObj = CreateCenteredChild("Label", btnObj.transform, new Vector2(260, 44), Vector2.zero);
        Text txt = txtObj.AddComponent(typeof(Text)) as Text;
        txt.font = defaultFont;
        txt.fontSize = 18;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1f, 1f, 1f, 0.92f);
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
