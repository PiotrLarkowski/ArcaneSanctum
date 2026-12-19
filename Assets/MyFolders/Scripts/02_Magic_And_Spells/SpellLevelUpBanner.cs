using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(SpellBook))]
public class SpellLevelUpBanner : MonoBehaviour {
    [Header("Ustawienia Baneru Awansu Zaklecia")]
    public float displayDuration = 3.5f;

    private SpellBook spellBook;
    private int[] trackedLevels;
    private Text bannerText;
    private float hideTimer = 0f;

    void Start()
    {
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
        BuildBannerUI();
        SyncInitialLevels();
    }

    void SyncInitialLevels()
    {
        if (spellBook == null || spellBook.knownSpells == null) return;
        trackedLevels = new int[spellBook.knownSpells.Length];
        for (int i = 0; i < spellBook.knownSpells.Length; i++)
        {
            trackedLevels[i] = spellBook.knownSpells[i].currentLevel;
        }
    }

    void Update()
    {
        if (spellBook == null || spellBook.knownSpells == null) return;

        if (trackedLevels == null || trackedLevels.Length != spellBook.knownSpells.Length)
        {
            SyncInitialLevels();
            return;
        }

        for (int i = 0; i < spellBook.knownSpells.Length; i++)
        {
            SpellData s = spellBook.knownSpells[i];
            if (s.currentLevel > trackedLevels[i])
            {
                trackedLevels[i] = s.currentLevel;
                ShowLevelUp(s);
            }
            else if (s.currentLevel < trackedLevels[i])
            {
                trackedLevels[i] = s.currentLevel;
            }
        }

        if (hideTimer > 0f)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f && bannerText != null)
            {
                bannerText.gameObject.SetActive(false);
            }
        }
    }

    void ShowLevelUp(SpellData spell)
    {
        if (bannerText == null) return;

        float reductionPct = (1f - spell.GetLevelEfficiencyMultiplier()) * 100f;
        bannerText.text = $"AWANS ZAKLECIA: {spell.spellName.ToUpper()}  —  POZIOM {spell.currentLevel}/99 (Tier {spell.CurrentTierRoman})\n" +
                          $"<size=17><color=#7DD3FC>Koszt Skupienia i Odnowienie: -{reductionPct:F1}%</color></size>";
        bannerText.gameObject.SetActive(true);
        hideTimer = displayDuration;
    }

    void BuildBannerUI()
    {
        GameObject canvasObj = new GameObject("SpellLevelUp_Canvas");
        Canvas c = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 18;
        CanvasScaler s = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920f, 1080f);

        GameObject txtObj = new GameObject("LevelUpText");
        txtObj.transform.SetParent(canvasObj.transform, false);
        RectTransform rt = txtObj.AddComponent(typeof(RectTransform)) as RectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(1100f, 68f);
        rt.anchoredPosition = new Vector2(0f, -106f);

        bannerText = txtObj.AddComponent(typeof(Text)) as Text;
        bannerText.font = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;
        bannerText.fontSize = 22;
        bannerText.fontStyle = FontStyle.Bold;
        bannerText.alignment = TextAnchor.MiddleCenter;
        bannerText.color = new Color(1f, 0.92f, 0.55f, 1f);
        bannerText.supportRichText = true;

        Outline outline = txtObj.AddComponent(typeof(Outline)) as Outline;
        outline.effectColor = new Color(0.04f, 0.04f, 0.08f, 0.95f);
        outline.effectDistance = new Vector2(1.6f, -1.6f);

        bannerText.gameObject.SetActive(false);
    }
}