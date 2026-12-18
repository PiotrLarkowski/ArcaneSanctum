using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Color = UnityEngine.Color;

public class DevConsole : MonoBehaviour {
    [Header("Ustawienia Konsoli Programisty")]
    public KeyCode toggleConsoleKey = KeyCode.BackQuote;

    private SpellBook spellBook;
    private MageStats mageStats;
    private MageController mageController;
    private SpellBookUI spellBookUI;

    private GameObject consolePanel;
    private InputField commandInput;
    private Text outputLogText;
    private Font defaultFont;
    private Sprite whiteSprite;

    private bool isOpen = false;
    private ArrayList logLines = new ArrayList();

    public bool IsOpen => isOpen;

    void Start()
    {
        FindPlayerReferences();
        EnsureEventSystemExists();
        defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;

        CreateWhiteSprite();
        BuildConsoleUI();

        AddLog("Konsola Programisty Arcane Sanctum gotowa. Wpisz 'help', aby zobaczyc liste komend.");
        consolePanel.SetActive(false);
    }

    void FindPlayerReferences()
    {
        spellBook = Object.FindFirstObjectByType(typeof(SpellBook)) as SpellBook;
        mageStats = Object.FindFirstObjectByType(typeof(MageStats)) as MageStats;
        mageController = Object.FindFirstObjectByType(typeof(MageController)) as MageController;
        spellBookUI = Object.FindFirstObjectByType(typeof(SpellBookUI)) as SpellBookUI;
    }

    void EnsureEventSystemExists()
    {
        EventSystem existing = Object.FindFirstObjectByType(typeof(EventSystem)) as EventSystem;
        if (existing == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent(typeof(EventSystem));
            esObj.AddComponent(typeof(StandaloneInputModule));
        }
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
        if (Input.GetKeyDown(toggleConsoleKey))
        {
            ToggleConsole();
            return;
        }

        if (isOpen)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                string raw = commandInput.text;
                if (!string.IsNullOrEmpty(raw))
                {
                    raw = raw.Replace("`", "").Replace("~", "").Trim();
                    if (!string.IsNullOrEmpty(raw))
                    {
                        ExecuteCommand(raw);
                    }
                    commandInput.text = "";
                }
                commandInput.ActivateInputField();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                ToggleConsole();
            }
        }
    }

    public void ToggleConsole()
    {
        if (spellBook == null) FindPlayerReferences();

        isOpen = !isOpen;
        consolePanel.SetActive(isOpen);

        if (mageController != null)
        {
            mageController.SetMenuCursorMode(isOpen);
        }

        if (isOpen)
        {
            commandInput.text = "";
            commandInput.ActivateInputField();
        }
    }

    void ExecuteCommand(string rawCommand)
    {
        AddLog($"> {rawCommand}");

        string[] parts = rawCommand.Split(' ');
        string cmd = parts[0].ToLower();

        if (cmd == "help")
        {
            AddLog("Dostepne komendy:");
            AddLog("  level <czar|all> <1-99>  - Ustawia poziom (np. 'level blink 31', 'level kula 61', 'level all 95')");
            AddLog("  cap <30|60|90|99>        - Podnosi maksymalny prog Biblioteki dla wszystkich czarow");
            AddLog("  library                  - Symuluje wizyte w Bibliotece (przelamuje progi 30/60/90)");
            AddLog("  focus                    - Odnawia 100% Skupienia oraz Zmeczenie, Glod i Pragnienie");
            AddLog("  clear                    - Czysci okno konsoli");
            return;
        }

        if (cmd == "clear")
        {
            logLines.Clear();
            RefreshLogDisplay();
            return;
        }

        if (cmd == "focus")
        {
            if (mageStats != null)
            {
                mageStats.currentFocus = mageStats.maxFocus;
                mageStats.RestoreAllSurvivalStats();
                AddLog("[OK] Skupienie i wszystkie potrzeby przetrwania ustawione na 100%.");
            }
            return;
        }

        if (cmd == "cd")
        {
            if (spellBook != null && spellBook.knownSpells != null)
            {
                for (int i = 0; i < spellBook.knownSpells.Length; i++)
                {
                    spellBook.knownSpells[i].currentCooldown = 0f;
                }
                AddLog("[OK] Zresetowano czasy odnowienia wszystkich zaklec.");
            }
            return;
        }

        if (cmd == "library")
        {
            if (spellBook != null)
            {
                spellBook.StudyInLibrary();
                if (spellBookUI != null && spellBookUI.IsOpen) spellBookUI.RefreshSpellList();
                AddLog("[OK] Wykonano sesje studiow w Bibliotece.");
            }
            return;
        }

        if (cmd == "cap")
        {
            if (parts.Length < 2 || !int.TryParse(parts[1], out int newCap))
            {
                AddLog("[BLAD] Uzycie: cap <liczba>, np. 'cap 60' lub 'cap 99'");
                return;
            }

            newCap = Mathf.Clamp(newCap, 30, 99);
            if (spellBook != null && spellBook.knownSpells != null)
            {
                for (int i = 0; i < spellBook.knownSpells.Length; i++)
                {
                    spellBook.knownSpells[i].currentLevelCap = newCap;
                }
                if (spellBookUI != null && spellBookUI.IsOpen) spellBookUI.RefreshSpellList();
                AddLog($"[OK] Maksymalny prog wszystkich zaklec ustawiono na poziom {newCap}.");
            }
            return;
        }

        if (cmd == "level")
        {
            if (parts.Length < 3 || !int.TryParse(parts[2], out int targetLvl))
            {
                AddLog("[BLAD] Uzycie: level <blink|platforma|kula|tarcza|all> <1-99>");
                return;
            }

            targetLvl = Mathf.Clamp(targetLvl, 1, 99);
            string targetName = parts[1].ToLower();

            if (spellBook == null || spellBook.knownSpells == null) return;

            int affected = 0;
            for (int i = 0; i < spellBook.knownSpells.Length; i++)
            {
                SpellData s = spellBook.knownSpells[i];
                string sLower = s.spellName.ToLower();

                bool matches = (targetName == "all")
                    || (targetName == "blink" && sLower.Contains("blink"))
                    || ((targetName == "platforma" || targetName == "winda") && sLower.Contains("platforma"))
                    || ((targetName == "kula" || targetName == "fireball" || targetName == "ogien") && sLower.Contains("kula"))
                    || ((targetName == "tarcza" || targetName == "lod" || targetName == "shield") && sLower.Contains("tarcza"));

                if (matches)
                {
                    s.currentLevel = targetLvl;
                    s.currentLevelCasts = 0;

                    if (targetLvl > 90) s.currentLevelCap = 99;
                    else if (targetLvl > 60) s.currentLevelCap = Mathf.Max(s.currentLevelCap, 90);
                    else if (targetLvl > 30) s.currentLevelCap = Mathf.Max(s.currentLevelCap, 60);

                    affected++;
                    AddLog($"[OK] '{s.spellName}' -> Poz. {s.currentLevel}/99 (Tier {s.CurrentTierRoman}, Limit: {s.currentLevelCap}, Koszt: {s.GetEffectiveFocusCost():F1})");
                }
            }

            if (affected == 0)
            {
                AddLog($"[BLAD] Nie znaleziono zaklecia pasujacego do '{targetName}'. Dostepne: blink, platforma, kula, tarcza, all.");
            }
            else if (spellBookUI != null && spellBookUI.IsOpen)
            {
                spellBookUI.RefreshSpellList();
            }
            return;
        }

        AddLog($"[BLAD] Nieznana komenda '{cmd}'. Wpisz 'help'.");
    }

    void AddLog(string msg)
    {
        logLines.Add(msg);
        if (logLines.Count > 11)
        {
            logLines.RemoveAt(0);
        }
        RefreshLogDisplay();
    }

    void RefreshLogDisplay()
    {
        if (outputLogText == null) return;
        string[] arr = new string[logLines.Count];
        for (int i = 0; i < logLines.Count; i++)
        {
            arr[i] = logLines[i] as string;
        }
        outputLogText.text = string.Join("\n", arr);
    }

    void BuildConsoleUI()
    {
        GameObject canvasObj = new GameObject("DevConsole_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        consolePanel = new GameObject("ConsolePanel");
        consolePanel.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRect = consolePanel.AddComponent(typeof(RectTransform)) as RectTransform;
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.sizeDelta = new Vector2(960, 290);
        panelRect.anchoredPosition = new Vector2(0, -10);

        Image panelBg = consolePanel.AddComponent(typeof(Image)) as Image;
        panelBg.sprite = whiteSprite;
        panelBg.color = new Color(0.04f, 0.05f, 0.08f, 0.92f);

        Outline outline = consolePanel.AddComponent(typeof(Outline)) as Outline;
        outline.effectColor = new Color(0.45f, 0.85f, 1f, 0.65f);
        outline.effectDistance = new Vector2(1.5f, 1.5f);

        GameObject logObj = new GameObject("LogText");
logObj.transform.SetParent(consolePanel.transform, false);
        RectTransform logRect = logObj.AddComponent(typeof(RectTransform)) as RectTransform;
        logRect.anchorMin = new Vector2(0.5f, 1f);
        logRect.anchorMax = new Vector2(0.5f, 1f);
        logRect.pivot = new Vector2(0.5f, 1f);
        logRect.sizeDelta = new Vector2(930, 230);
        logRect.anchoredPosition = new Vector2(0, -10);
        outputLogText = logObj.AddComponent(typeof(Text)) as Text;
        outputLogText.font = defaultFont;
        outputLogText.fontSize = 14;
        outputLogText.lineSpacing = 1.2f;
        outputLogText.alignment = TextAnchor.LowerLeft;
        outputLogText.color = new Color(0.85f, 0.94f, 0.88f, 0.98f);
        GameObject inputObj = new GameObject("CommandInput");
        inputObj.transform.SetParent(consolePanel.transform, false);
        RectTransform inputRect = inputObj.AddComponent(typeof(RectTransform)) as RectTransform;
        inputRect.anchorMin = new Vector2(0.5f, 0f);
        inputRect.anchorMax = new Vector2(0.5f, 0f);
        inputRect.pivot = new Vector2(0.5f, 0f);
        inputRect.sizeDelta = new Vector2(930, 34);
        inputRect.anchoredPosition = new Vector2(0, 10);
        Image inputBg = inputObj.AddComponent(typeof(Image)) as Image;
        inputBg.sprite = whiteSprite;
        inputBg.color = new Color(0.1f, 0.12f, 0.17f, 0.98f);
        commandInput = inputObj.AddComponent(typeof(InputField)) as InputField;
        GameObject textChild = new GameObject("Text");
        textChild.transform.SetParent(inputObj.transform, false);
        RectTransform txtRect = textChild.AddComponent(typeof(RectTransform)) as RectTransform;
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = new Vector2(10, 4);
        txtRect.offsetMax = new Vector2(-10, -4);
        Text inputTxt = textChild.AddComponent(typeof(Text)) as Text;
        inputTxt.font = defaultFont;
        inputTxt.fontSize = 15;
        inputTxt.alignment = TextAnchor.MiddleLeft;
        inputTxt.color = Color.white;
        inputTxt.supportRichText = false;
        GameObject placeholderChild = new GameObject("Placeholder");
        placeholderChild.transform.SetParent(inputObj.transform, false);
        RectTransform phRect = placeholderChild.AddComponent(typeof(RectTransform)) as RectTransform;
        phRect.anchorMin = Vector2.zero;
        phRect.anchorMax = Vector2.one;
        phRect.offsetMin = new Vector2(10, 4);
        phRect.offsetMax = new Vector2(-10, -4);
        Text phTxt = placeholderChild.AddComponent(typeof(Text)) as Text;
        phTxt.font = defaultFont;
        phTxt.fontSize = 14;
        phTxt.fontStyle = FontStyle.Italic;
        phTxt.alignment = TextAnchor.MiddleLeft;
        phTxt.color = new Color(0.55f, 0.6f, 0.7f, 0.8f);
        phTxt.text = "Wpisz komende (np. 'level blink 31' lub 'help') i wcisnij Enter...";
        commandInput.textComponent = inputTxt;
        commandInput.placeholder = phTxt;
    }
}