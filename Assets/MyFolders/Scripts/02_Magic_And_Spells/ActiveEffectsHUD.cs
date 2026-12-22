using System.Collections;
using UnityEngine;

public class ActiveEffectsHUD : MonoBehaviour {
    public static ActiveEffectsHUD Instance;

    [Header("Ustawienia Pozycji (Srodek Gora)")]
    public float topMarginY = 58f;
    public float diamondSize = 28f;
    public float spacing = 14f;

    private ArrayList activeBuffNames = new ArrayList();
    private ArrayList activeBuffCodes = new ArrayList();
    private ArrayList activeBuffTimers = new ArrayList();

    private Texture2D whiteTex;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(gameObject);
    }

    private void Update()
    {
        for (int i = activeBuffTimers.Count - 1; i >= 0; i--)
        {
            float t = (float)activeBuffTimers[i] - Time.deltaTime;
            if (t <= 0f)
            {
                activeBuffNames.RemoveAt(i);
                activeBuffCodes.RemoveAt(i);
                activeBuffTimers.RemoveAt(i);
            }
            else
            {
                activeBuffTimers[i] = t;
            }
        }
    }

    public void AddOrRefreshBuff(string buffName, string shortCode, float duration)
    {
        int idx = activeBuffNames.IndexOf(buffName);
        if (idx >= 0)
        {
            activeBuffTimers[idx] = Mathf.Max((float)activeBuffTimers[idx], duration);
            return;
        }

        activeBuffNames.Add(buffName);
        activeBuffCodes.Add(shortCode);
        activeBuffTimers.Add(duration);
    }

    public void RemoveBuff(string buffName)
    {
        int idx = activeBuffNames.IndexOf(buffName);
        if (idx >= 0)
        {
            activeBuffNames.RemoveAt(idx);
            activeBuffCodes.RemoveAt(idx);
            activeBuffTimers.RemoveAt(idx);
        }
    }

    private void OnGUI()
    {
        if (whiteTex == null)
        {
            whiteTex = new Texture2D(1, 1);
            whiteTex.SetPixel(0, 0, Color.white);
            whiteTex.Apply();
        }

        float centerX = Screen.width * 0.5f;

        // 1. GORNA LINIA: AKTYWNE KLATWY (Negatywne)
        ArrayList curseCodes = new ArrayList();
        ArrayList curseTimers = new ArrayList();

        if (MageCurseSystem.Instance != null)
        {
            if (MageCurseSystem.Instance.HasMagicSeal)
            {
                curseCodes.Add("BM"); // Blokada Magii
                float t = MageCurseSystem.Instance.academyMagicSealActive ? -1f : MageCurseSystem.Instance.combatMagicSealTimer;
                curseTimers.Add(t);
            }

            if (MageCurseSystem.Instance.HasSilenceCurse)
            {
                curseCodes.Add("PC"); // Pieczec Ciszy
                float t = MageCurseSystem.Instance.librarySilenceCurseActive ? -1f : MageCurseSystem.Instance.combatSilenceTimer;
                curseTimers.Add(t);
            }
        }

        DrawDiamondRow(centerX, topMarginY, curseCodes, curseTimers, new Color(0.68f, 0.14f, 0.28f, 0.92f), new Color(1f, 0.45f, 0.55f, 1f));

        // 2. DOLNA LINIA ZARAZ POD NIA: BUFFY (Klatwy Pomocnicze)
        float buffRowY = topMarginY + diamondSize + 22f;
        DrawDiamondRow(centerX, buffRowY, activeBuffCodes, activeBuffTimers, new Color(0.16f, 0.42f, 0.65f, 0.92f), new Color(0.95f, 0.82f, 0.42f, 1f));
    }

    private void DrawDiamondRow(float centerX, float posY, ArrayList codes, ArrayList timers, Color fillColor, Color borderColor)
    {
        int count = codes.Count;
        if (count == 0) return;

        float step = diamondSize + spacing;
        float startX = centerX - ((count - 1) * step) * 0.5f;

        GUIStyle codeStyle = new GUIStyle(GUI.skin.label);
        codeStyle.alignment = TextAnchor.MiddleCenter;
        codeStyle.fontSize = 10;
        codeStyle.fontStyle = FontStyle.Bold;
        codeStyle.normal.textColor = Color.white;

        GUIStyle timerStyle = new GUIStyle(GUI.skin.label);
        timerStyle.alignment = TextAnchor.UpperCenter;
        timerStyle.fontSize = 9;
        timerStyle.normal.textColor = new Color(0.92f, 0.92f, 0.95f, 0.9f);

        for (int i = 0; i < count; i++)
        {
            Vector2 center = new Vector2(startX + i * step, posY);
            DrawSingleDiamond(center, diamondSize, fillColor, borderColor);

            string code = (string)codes[i];
            GUI.Label(new Rect(center.x - 18f, center.y - 12f, 36f, 24f), code, codeStyle);

            float timer = (float)timers[i];
            string timerText = (timer < 0f) ? "∞" : Mathf.CeilToInt(timer) + "s";
            GUI.Label(new Rect(center.x - 22f, center.y + diamondSize * 0.65f, 44f, 16f), timerText, timerStyle);
        }
    }

    private void DrawSingleDiamond(Vector2 center, float size, Color fill, Color border)
    {
        Matrix4x4 savedMatrix = GUI.matrix;
        Color savedColor = GUI.color;

        GUIUtility.RotateAroundPivot(45f, center);

        GUI.color = border;
        GUI.DrawTexture(new Rect(center.x - (size + 4f) * 0.5f, center.y - (size + 4f) * 0.5f, size + 4f, size + 4f), whiteTex);

        GUI.color = fill;
        GUI.DrawTexture(new Rect(center.x - size * 0.5f, center.y - size * 0.5f, size, size), whiteTex);

        GUI.matrix = savedMatrix;
        GUI.color = savedColor;
    }
}