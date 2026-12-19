using UnityEngine;

public class SummoningWell : MonoBehaviour {
    public static bool IsAnyMenuOpen { get; private set; }

    [Header("Parametry Studni")]
    public string promptText = "[F] Użyj Studni";
    public string menuTitle = "STUDNIA DORMITORIUM";
    public float interactRange = 3.2f;
    public float menuWalkSpeed = 4.0f;

    private MageController playerMage;
    private CharacterController charController;
    private MageStats mageStats;
    private bool isMenuOpen = false;
    private string activeCategory = "";
    private InteractionOptionBase[] allOptions;

    private float feedbackTimer = 0f;
    private string feedbackMessage = "";

    private void Start()
    {
        playerMage = FindFirstObjectByType(typeof(MageController)) as MageController;
        if (playerMage != null)
        {
            charController = playerMage.GetComponent(typeof(CharacterController)) as CharacterController;
            mageStats = playerMage.GetComponent(typeof(MageStats)) as MageStats;
        }

        RefreshOptionsList();
    }

    public void RefreshOptionsList()
    {
        Component[] raw = GetComponents(typeof(InteractionOptionBase));
        allOptions = new InteractionOptionBase[raw.Length];
        for (int i = 0; i < raw.Length; i++)
        {
            allOptions[i] = raw[i] as InteractionOptionBase;
        }

        for (int i = 0; i < allOptions.Length - 1; i++)
        {
            for (int j = 0; j < allOptions.Length - i - 1; j++)
            {
                if (allOptions[j].SortOrder > allOptions[j + 1].SortOrder)
                {
                    InteractionOptionBase temp = allOptions[j];
                    allOptions[j] = allOptions[j + 1];
                    allOptions[j + 1] = temp;
                }
            }
        }
    }

    private void Update()
    {
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
        }

        if (playerMage == null) return;

        float dist = Vector3.Distance(transform.position, playerMage.transform.position);

        if (isMenuOpen)
        {
            HandleMenuWalkAway();

            if (dist > interactRange + 0.8f || Input.GetKeyDown(KeyCode.Escape))
            {
                CloseMenu();
            }
            return;
        }

        if (dist <= interactRange && Input.GetKeyDown(KeyCode.F))
        {
            RefreshOptionsList();
            OpenMenu();
        }
    }

    private void HandleMenuWalkAway()
    {
        if (charController == null) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f)
        {
            Vector3 moveDir = (playerMage.transform.right * h + playerMage.transform.forward * v).normalized;
            charController.SimpleMove(moveDir * menuWalkSpeed);
        }
    }

    private void LateUpdate()
    {
        if (isMenuOpen)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void OpenMenu()
    {
        isMenuOpen = true;
        IsAnyMenuOpen = true;
        activeCategory = "";

        if (playerMage != null) playerMage.enabled = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void CloseMenu()
    {
        isMenuOpen = false;
        IsAnyMenuOpen = false;
        activeCategory = "";

        if (playerMage != null) playerMage.enabled = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void ShowFeedback(string msg)
    {
        if (string.IsNullOrEmpty(msg)) return;
        feedbackMessage = msg;
        feedbackTimer = 3.0f;
    }

    private void OnGUI()
    {
        GUI.depth = 100;

        if (feedbackTimer > 0f)
        {
            GUIStyle fbStyle = new GUIStyle(GUI.skin.box);
            fbStyle.fontSize = 15;
            fbStyle.alignment = TextAnchor.MiddleCenter;
            fbStyle.normal.textColor = new Color(0.55f, 0.90f, 1.0f);

            float fw = 500f;
            float fh = 38f;
            GUI.Box(new Rect((Screen.width - fw) * 0.5f, Screen.height * 0.14f, fw, fh), feedbackMessage, fbStyle);
        }

        if (isMenuOpen)
        {
            if (Time.timeScale == 0f) return;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            DrawExpandableMenu();
            DrawCustomCursor();
            return;
        }

        if (playerMage == null) return;

        float dist = Vector3.Distance(transform.position, playerMage.transform.position);
        if (dist <= interactRange)
        {
            GUIStyle promptStyle = new GUIStyle(GUI.skin.box);
            promptStyle.fontSize = 17;
            promptStyle.alignment = TextAnchor.MiddleCenter;
            promptStyle.normal.textColor = Color.white;

            float pw = 320f;
            float ph = 40f;
            GUI.Box(new Rect((Screen.width - pw) * 0.5f, Screen.height * 0.72f, pw, ph), promptText, promptStyle);
        }
    }

    private void DrawExpandableMenu()
    {
        string[] categories = new string[] { "Twórz", "Przyzwij" };

        int expandedItemsCount = 0;
        if (!string.IsNullOrEmpty(activeCategory) && allOptions != null)
        {
            for (int i = 0; i < allOptions.Length; i++)
            {
                if (allOptions[i] != null && allOptions[i].CategoryName == activeCategory)
                {
                    expandedItemsCount++;
                }
            }
        }

        float menuW = 420f;
        float btnH = 40f;
        float subBtnH = 36f;
        float spacing = 6f;
        float headerH = 44f;

        float totalContentH = (categories.Length * (btnH + spacing)) + (expandedItemsCount * (subBtnH + spacing));
        float menuH = headerH + totalContentH + 16f;

        float startX = (Screen.width - menuW) * 0.5f;
        float startY = (Screen.height - menuH) * 0.5f;

        GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.fontSize = 16;
        boxStyle.fontStyle = FontStyle.Bold;
        boxStyle.normal.textColor = new Color(0.85f, 0.92f, 1.0f);

        GUI.Box(new Rect(startX, startY, menuW, menuH), "\n" + menuTitle, boxStyle);

        GUIStyle catStyle = new GUIStyle(GUI.skin.button);
        catStyle.fontSize = 16;
        catStyle.fontStyle = FontStyle.Bold;
        catStyle.alignment = TextAnchor.MiddleLeft;
        catStyle.padding = new RectOffset(16, 12, 0, 0);

        GUIStyle subStyle = new GUIStyle(GUI.skin.button);
        subStyle.fontSize = 14;
        subStyle.alignment = TextAnchor.MiddleLeft;
        subStyle.padding = new RectOffset(32, 12, 0, 0);

        float currentY = startY + headerH;

        for (int c = 0; c < categories.Length; c++)
        {
            string cat = categories[c];
            bool isExpanded = (activeCategory == cat);
            string prefix = isExpanded ? "▼ " : "▶ ";

            if (GUI.Button(new Rect(startX + 16f, currentY, menuW - 32f, btnH), prefix + cat, catStyle))
            {
                activeCategory = isExpanded ? "" : cat;
            }
            currentY += btnH + spacing;

            if (isExpanded && allOptions != null)
            {
                for (int i = 0; i < allOptions.Length; i++)
                {
                    InteractionOptionBase opt = allOptions[i];
                    if (opt == null || opt.CategoryName != cat) continue;

                    if (GUI.Button(new Rect(startX + 28f, currentY, menuW - 44f, subBtnH), "• " + opt.OptionLabel, subStyle))
                    {
                        string msg = opt.ExecuteOption(playerMage, mageStats);
                        ShowFeedback(msg);
                        if (opt.CloseMenuAfterUse) CloseMenu();
                    }
                    currentY += subBtnH + spacing;
                }
            }
        }
    }

    private void DrawCustomCursor()
    {
        if (Event.current == null) return;

        Vector2 mPos = Event.current.mousePosition;
        Color prevColor = GUI.color;

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(mPos.x - 2f, mPos.y - 2f, 14f, 14f), Texture2D.whiteTexture);

        GUI.color = new Color(0.4f, 0.85f, 1.0f);
        GUI.DrawTexture(new Rect(mPos.x, mPos.y, 10f, 10f), Texture2D.whiteTexture);

        GUI.color = prevColor;
    }
}