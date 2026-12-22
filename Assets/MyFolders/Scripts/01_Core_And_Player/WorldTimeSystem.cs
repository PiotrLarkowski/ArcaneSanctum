using UnityEngine;

public class WorldTimeSystem : MonoBehaviour {
    public static WorldTimeSystem Instance;

    [Header("Ustawienia Czasu Gry")]
    [Range(0f, 24f)] public float currentHour = 8.0f;
    public int currentDay = 1;
    public float gameMinutesPerRealSecond = 1.0f;
    public float timeMultiplier = 1.0f;

    [Header("Wyglad Zegara Analogowego (HUD)")]
    public bool showClockOnHUD = true;
    public float clockRadius = 46f;
    public Vector2 topRightMargin = new Vector2(20f, 20f);

    private Texture2D whiteTex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        float deltaGameHours = (gameMinutesPerRealSecond * timeMultiplier * Time.deltaTime) / 60f;
        AdvanceHours(deltaGameHours);
    }

    public void AdvanceHours(float hoursToAdd)
    {
        if (hoursToAdd <= 0f) return;

        currentHour += hoursToAdd;
        while (currentHour >= 24f)
        {
            currentHour -= 24f;
            currentDay++;
        }
    }

    public float GetHoursUntil(int targetHour24)
    {
        float target = Mathf.Clamp(targetHour24, 0, 23);
        float diff = target - currentHour;
        if (diff <= 0.05f)
        {
            diff += 24f;
        }
        return diff;
    }

    public void SetTimeMultiplier(float multiplier)
    {
        timeMultiplier = Mathf.Max(0f, multiplier);
    }

    private void EnsureTexture()
    {
        if (whiteTex == null)
        {
            whiteTex = new Texture2D(1, 1);
            whiteTex.SetPixel(0, 0, Color.white);
            whiteTex.Apply();
        }
    }

    private void OnGUI()
    {
        if (!showClockOnHUD) return;

        EnsureTexture();

        Vector2 center = new Vector2(
            Screen.width - clockRadius - topRightMargin.x,
            clockRadius + topRightMargin.y
        );

        DrawAnalogClock(center, clockRadius, currentHour, "DZIEN " + currentDay);
    }

    public void DrawAnalogClock(Vector2 center, float radius, float hourValue, string bottomLabel)
    {
        EnsureTexture();

        // Obwod tarczy (36 odcinkow)
        int segments = 36;
        Color ringColor = new Color(0.78f, 0.68f, 0.45f, 0.9f);
        for (int i = 0; i < segments; i++)
        {
            float a1 = (i * 2f * Mathf.PI) / segments;
            float a2 = ((i + 1) * 2f * Mathf.PI) / segments;
            Vector2 p1 = center + new Vector2(Mathf.Sin(a1), -Mathf.Cos(a1)) * radius;
            Vector2 p2 = center + new Vector2(Mathf.Sin(a2), -Mathf.Cos(a2)) * radius;
            DrawLine(p1, p2, ringColor, 2.0f);
        }

        // Cyfry 1 - 12 na tarczy
        GUIStyle numStyle = new GUIStyle(GUI.skin.label);
        numStyle.alignment = TextAnchor.MiddleCenter;
        numStyle.fontSize = Mathf.Max(9, Mathf.RoundToInt(radius * 0.22f));
        numStyle.normal.textColor = new Color(0.92f, 0.88f, 0.78f, 0.95f);

        float numDist = radius * 0.76f;
        for (int h = 1; h <= 12; h++)
        {
            float angle = (h / 12f) * 2f * Mathf.PI;
            Vector2 pos = center + new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle)) * numDist;
            GUI.Label(new Rect(pos.x - 12f, pos.y - 10f, 24f, 20f), h.ToString(), numStyle);
        }

        // Wskazowka godzinowa i minutowa
        float hour12 = hourValue % 12f;
        float minuteFrac = hourValue - Mathf.Floor(hourValue);

        float hourAngle = (hour12 / 12f) * 2f * Mathf.PI;
        float minAngle = minuteFrac * 2f * Mathf.PI;

        Vector2 hourEnd = center + new Vector2(Mathf.Sin(hourAngle), -Mathf.Cos(hourAngle)) * (radius * 0.48f);
        Vector2 minEnd = center + new Vector2(Mathf.Sin(minAngle), -Mathf.Cos(minAngle)) * (radius * 0.66f);

        DrawLine(center, minEnd, new Color(0.75f, 0.82f, 0.95f, 0.9f), 1.8f);
        DrawLine(center, hourEnd, new Color(0.95f, 0.80f, 0.35f, 1.0f), 3.0f);

        // Srodek tarczy i podpis pod zegarem (AM/PM + Dzien)
        GUI.color = new Color(0.95f, 0.80f, 0.35f, 1.0f);
        GUI.DrawTexture(new Rect(center.x - 3f, center.y - 3f, 6f, 6f), whiteTex);
        GUI.color = Color.white;

        string period = (hourValue >= 6f && hourValue < 18f) ? "DZIEN" : "NOC";
        numStyle.fontSize = 10;
        GUI.Label(new Rect(center.x - 55f, center.y + radius + 4f, 110f, 18f), bottomLabel + " (" + period + ")", numStyle);
    }

    private void DrawLine(Vector2 p1, Vector2 p2, Color color, float width)
    {
        Matrix4x4 savedMatrix = GUI.matrix;
        Color savedColor = GUI.color;

        float angle = Mathf.Atan2(p2.y - p1.y, p2.x - p1.x) * Mathf.Rad2Deg;
        float len = Vector2.Distance(p1, p2);

        GUI.color = color;
        GUIUtility.RotateAroundPivot(angle, p1);
        GUI.DrawTexture(new Rect(p1.x, p1.y - width * 0.5f, len, width), whiteTex);

        GUI.matrix = savedMatrix;
        GUI.color = savedColor;
    }
}