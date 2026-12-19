using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(MageHUDRoot))]
[RequireComponent(typeof(MageStats))]
[RequireComponent(typeof(SpellBook))]
[RequireComponent(typeof(SpellCaster))]
public class FocusAndElementsHUD : MonoBehaviour {
    private MageHUDRoot root;
    private MageStats stats;
    private SpellBook book;
    private SpellCaster caster;

    private Image focusFill;
    private RectTransform costRect;
    private Image costImg;
    private float barWidth = 454f;

    private Image[] orbIcons;
    private Text spellCaption;

    void Start()
    {
        root = GetComponent(typeof(MageHUDRoot)) as MageHUDRoot;
        stats = GetComponent(typeof(MageStats)) as MageStats;
        book = GetComponent(typeof(SpellBook)) as SpellBook;
        caster = GetComponent(typeof(SpellCaster)) as SpellCaster;

        Transform parent = root.HudCanvasTransform;

        GameObject capObj = MakeBottomBox("SpellCaption", parent, new Vector2(560f, 44f), new Vector2(0f, 224f));
        spellCaption = capObj.AddComponent(typeof(Text)) as Text;
        spellCaption.font = root.UiFont;
        spellCaption.fontSize = 21;
        spellCaption.fontStyle = FontStyle.Bold;
        spellCaption.alignment = TextAnchor.MiddleCenter;
        spellCaption.supportRichText = true;

        Outline capOutline = capObj.AddComponent(typeof(Outline)) as Outline;
        capOutline.effectColor = new Color(0.05f, 0.03f, 0.08f, 0.9f);
        capOutline.effectDistance = new Vector2(1.5f, -1.5f);

        int max = caster.maxElementsInCombo;
        orbIcons = new Image[max];
        float startOrb = -((26f * max) + (12f * (max - 1))) * 0.5f + 13f;
        for (int i = 0; i < max; i++)
        {
            GameObject slot = MakeBottomBox("Orb_" + i, parent, new Vector2(30f, 30f), new Vector2(startOrb + i * 38f, 188f));
            Image bg = slot.AddComponent(typeof(Image)) as Image;
            bg.sprite = root.RoundSprite;
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.65f);

            GameObject fill = MakeCenterBox("Fill", slot.transform, new Vector2(26f, 26f), Vector2.zero);
            orbIcons[i] = fill.AddComponent(typeof(Image)) as Image;
            orbIcons[i].sprite = root.RoundSprite;
            orbIcons[i].color = Color.clear;
        }


        GameObject barBg = MakeBottomBox("FocusBG", parent, new Vector2(458f, 16f), new Vector2(0f, 152f));
        Image bgImg = barBg.AddComponent(typeof(Image)) as Image;
        bgImg.sprite = root.FlatSprite;
        bgImg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

        GameObject barFill = MakeCenterBox("FocusFill", barBg.transform, new Vector2(barWidth, 12f), Vector2.zero);
        focusFill = barFill.AddComponent(typeof(Image)) as Image;
        focusFill.sprite = root.FlatSprite;
        focusFill.color = new Color(0.25f, 0.65f, 1f, 1f);
        focusFill.type = Image.Type.Filled;
        focusFill.fillMethod = Image.FillMethod.Horizontal;

        GameObject prev = new GameObject("CostPreview");
        prev.transform.SetParent(barFill.transform, false);
        costRect = prev.AddComponent(typeof(RectTransform)) as RectTransform;
        costRect.anchorMin = new Vector2(0f, 0.5f);
        costRect.anchorMax = new Vector2(0f, 0.5f);
        costRect.pivot = new Vector2(1f, 0.5f);
        costRect.sizeDelta = new Vector2(0f, 12f);
        costImg = prev.AddComponent(typeof(Image)) as Image;
        costImg.sprite = root.FlatSprite;

        float startX = -((68f * 6f) + (10f * 5f)) * 0.5f + 34f;
        for (int i = 0; i < 6; i++)
        {
            GameObject box = MakeBottomBox("Elem_" + (i + 1), parent, new Vector2(68f, 68f), new Vector2(startX + i * 78f, 75f));
            Image frame = box.AddComponent(typeof(Image)) as Image;
            frame.sprite = root.FlatSprite;
            frame.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

            GameObject inner = MakeCenterBox("Inner", box.transform, new Vector2(64f, 64f), Vector2.zero);
            Image tint = inner.AddComponent(typeof(Image)) as Image;
            tint.sprite = root.FlatSprite;
            tint.color = book.baseElements[i].elementColor * 0.7f;

            GameObject num = MakeCenterBox("Num", box.transform, new Vector2(22f, 22f), new Vector2(-21f, 21f));
            Text t = num.AddComponent(typeof(Text)) as Text;
            t.font = root.UiFont;
            t.fontSize = 14;
            t.fontStyle = FontStyle.Bold;
            t.color = new Color(1f, 1f, 1f, 0.85f);
            t.text = (i + 1).ToString();
        }
    }

    void Update()
    {
        float ratio = stats.currentFocus / stats.maxFocus;
        focusFill.fillAmount = ratio;

        float cost = caster.CalculateQueuedFocusCost();
        if (cost > 0f && stats.currentFocus > 0f)
        {
            costRect.anchoredPosition = new Vector2(ratio * barWidth, 0f);
            costRect.sizeDelta = new Vector2((Mathf.Min(cost, stats.currentFocus) / stats.maxFocus) * barWidth, 12f);
            costImg.color = cost > stats.currentFocus ? new Color(1f, 0.25f, 0.25f, 0.75f) : new Color(1f, 0.9f, 0.15f, 0.65f);
        }
        else costRect.sizeDelta = new Vector2(0f, 12f);

        ArrayList q = caster.QueuedElements;
        for (int i = 0; i < orbIcons.Length; i++)
            orbIcons[i].color = i < q.Count ? book.baseElements[(int)q[i]].elementColor : Color.clear;

        SpellData s = caster.GetMatchedSpell();
        if (s != null)
        {
            spellCaption.color = s.IsOnCooldown ? new Color(1f, 0.35f, 0.25f, 1f) : Color.Lerp(s.spellColor, Color.white, 0.55f);
            spellCaption.text = s.IsOnCooldown ? $"{s.spellName.ToUpper()} (ODNOWIENIE: {s.currentCooldown:F1}s)" : $"{s.spellName.ToUpper()} (LPM)";
        }
        else spellCaption.text = "";
    }

    GameObject MakeBottomBox(string n, Transform p, Vector2 sz, Vector2 pos)
    {
        GameObject o = new GameObject(n);
        o.transform.SetParent(p, false);
        RectTransform r = o.AddComponent(typeof(RectTransform)) as RectTransform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0f);
        r.sizeDelta = sz;
        r.anchoredPosition = pos;
        return o;
    }

    GameObject MakeCenterBox(string n, Transform p, Vector2 sz, Vector2 pos)
    {
        GameObject o = new GameObject(n);
        o.transform.SetParent(p, false);
        RectTransform r = o.AddComponent(typeof(RectTransform)) as RectTransform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = sz;
        r.anchoredPosition = pos;
        return o;
    }
}