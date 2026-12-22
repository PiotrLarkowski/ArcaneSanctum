using System.Collections;
using UnityEngine;

public class BookReadingUI : MonoBehaviour {
    public static BookReadingUI Instance;

    [Header("Parametry Czytania Ksiag")]
    public float staminaCostPerFullBook = 140f;
    public float hoursPerFullBook = 10f;
    public float minStaminaToRead = 5f;

    private bool isReading = false;
    private string activeBookId = "";
    private string activeBookTitle = "";
    private float currentBookProgress = 0f;
    private int speedStep = 0;

    private ArrayList completedBookIds = new ArrayList();
    private ArrayList partialBookIds = new ArrayList();
    private ArrayList partialBookProgress = new ArrayList();

    private MageStats mageStats;
    private Texture2D barTex;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(gameObject);
    }

    private void Start()
    {
        mageStats = FindFirstObjectByType(typeof(MageStats)) as MageStats;
    }

    public bool IsBookCompleted(string bookId)
    {
        return completedBookIds.Contains(bookId);
    }

    public void StartReadingBook(string bookId, string bookTitle)
    {
        if (isReading) return;

        if (IsBookCompleted(bookId))
        {
            Debug.Log("[NAUKA] Juz przeczytales te ksiege od deski do deski: " + bookTitle);
            return;
        }

        if (mageStats == null) mageStats = FindFirstObjectByType(typeof(MageStats)) as MageStats;
        if (mageStats != null && mageStats.stamina <= minStaminaToRead)
        {
            Debug.Log("[NAUKA] Jestes zbyt zmeczony, by czytac. Musisz sie wyspac!");
            return;
        }

        activeBookId = bookId;
        activeBookTitle = bookTitle;
        currentBookProgress = LoadPartialProgress(bookId);
        speedStep = 0;
        isReading = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (!isReading) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StopReading(false);
            return;
        }

        float mult = GetCurrentSpeedMultiplier();
        if (WorldTimeSystem.Instance != null)
        {
            WorldTimeSystem.Instance.SetTimeMultiplier(mult);
        }

        float realDelta = Time.deltaTime;
        float gameMinutesBase = (WorldTimeSystem.Instance != null) ? WorldTimeSystem.Instance.gameMinutesPerRealSecond : 0.5f;
        float gameHoursStep = (gameMinutesBase * mult * realDelta) / 60f;

        float progressDelta = gameHoursStep / Mathf.Max(0.5f, hoursPerFullBook);
        currentBookProgress = Mathf.Clamp01(currentBookProgress + progressDelta);

        if (mageStats != null)
        {
            float staminaDrain = progressDelta * staminaCostPerFullBook;
            mageStats.stamina = Mathf.Clamp(mageStats.stamina - staminaDrain, 0f, 100f);

            if (mageStats.stamina <= minStaminaToRead && currentBookProgress < 1f)
            {
                Debug.Log("[NAUKA] Oczy zamykaja sie ze zmeczenia! Czas na sen w Dormitorium.");
                StopReading(false);
                return;
            }
        }

        if (currentBookProgress >= 1f)
        {
            CompleteBook();
        }
    }

    private void CompleteBook()
    {
        completedBookIds.Add(activeBookId);
        RemovePartialProgress(activeBookId);

        if (mageStats != null)
        {
            mageStats.maxFocus += 1f;
            mageStats.currentFocus = Mathf.Min(mageStats.currentFocus + 1f, mageStats.maxFocus);
        }

        Debug.Log("[NAUKA UKONCZONA] Przeczytano: " + activeBookTitle + " (+1 pkt Maksymalnego Skupienia!)");
        StopReading(true);
    }

    public void StopReading(bool finished)
    {
        if (!finished && activeBookId != "")
        {
            SavePartialProgress(activeBookId, currentBookProgress);
        }

        isReading = false;
        speedStep = 0;

        if (WorldTimeSystem.Instance != null)
        {
            WorldTimeSystem.Instance.SetTimeMultiplier(1.0f);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private float GetCurrentSpeedMultiplier()
    {
        if (speedStep == 1) return 15f;
        if (speedStep == 2) return 40f;
        return 1f;
    }

    private float LoadPartialProgress(string bookId)
    {
        int idx = partialBookIds.IndexOf(bookId);
        if (idx >= 0) return (float)partialBookProgress[idx];
        return 0f;
    }

    private void SavePartialProgress(string bookId, float value)
    {
        int idx = partialBookIds.IndexOf(bookId);
        if (idx >= 0) partialBookProgress[idx] = value;
        else
        {
            partialBookIds.Add(bookId);
            partialBookProgress.Add(value);
        }
    }

    private void RemovePartialProgress(string bookId)
    {
        int idx = partialBookIds.IndexOf(bookId);
        if (idx >= 0)
        {
            partialBookIds.RemoveAt(idx);
            partialBookProgress.RemoveAt(idx);
        }
    }

    private void OnGUI()
    {
        if (!isReading) return;

        if (barTex == null)
        {
            barTex = new Texture2D(1, 1);
            barTex.SetPixel(0, 0, Color.white);
            barTex.Apply();
        }

        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;

        // Ciemne tlo panelu na srodku ekranu
        GUI.color = new Color(0.08f, 0.08f, 0.11f, 0.92f);
        GUI.DrawTexture(new Rect(cx - 210f, cy - 155f, 420f, 310f), barTex);
        GUI.color = Color.white;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.fontSize = 15;
        titleStyle.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(cx - 195f, cy - 145f, 390f, 26f), "STUDIOWANIE: " + activeBookTitle.ToUpper(), titleStyle);

        // Pasek Wytrzymalosci nad zegarami
        float stam = (mageStats != null) ? mageStats.stamina : 100f;
        GUI.color = new Color(0.2f, 0.2f, 0.22f, 1f);
        GUI.DrawTexture(new Rect(cx - 150f, cy - 108f, 300f, 20f), barTex);
        GUI.color = (stam > 25f) ? new Color(0.25f, 0.72f, 0.38f, 1f) : new Color(0.85f, 0.25f, 0.25f, 1f);
        GUI.DrawTexture(new Rect(cx - 148f, cy - 106f, 296f * (stam / 100f), 16f), barTex);
        GUI.color = Color.white;

        titleStyle.fontSize = 11;
        GUI.Label(new Rect(cx - 150f, cy - 109f, 300f, 22f), "WYTRZYMALOSC: " + Mathf.RoundToInt(stam) + "%", titleStyle);

        // Dwa zegary ponizej paska (Czas Swiata + Postep Ksiegi)
        if (WorldTimeSystem.Instance != null)
        {
            WorldTimeSystem.Instance.DrawAnalogClock(new Vector2(cx - 95f, cy + 5f), 54f, WorldTimeSystem.Instance.currentHour, "CZAS SWIATA");
            float bookClockHour = currentBookProgress * 12f;
            int pct = Mathf.RoundToInt(currentBookProgress * 100f);
            WorldTimeSystem.Instance.DrawAnalogClock(new Vector2(cx + 95f, cy + 5f), 54f, bookClockHour, "KSIEGA: " + pct + "%");
        }

        // Przyciski pod zegarami
        string speedLabel = "PRZYSPIESZ CZAS (" + Mathf.RoundToInt(GetCurrentSpeedMultiplier()) + "x)";
        if (GUI.Button(new Rect(cx - 145f, cy + 98f, 175f, 32f), speedLabel))
        {
            speedStep = (speedStep + 1) % 3;
        }

        if (GUI.Button(new Rect(cx + 40f, cy + 98f, 105f, 32f), "PRZERWIJ"))
        {
            StopReading(false);
        }
    }
}