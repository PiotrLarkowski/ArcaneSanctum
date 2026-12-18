using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(MageHUDRoot))]
[RequireComponent(typeof(SpellBook))]
public class QuickSlotsHUD : MonoBehaviour {
    [Header("Wymagania odblokowania slotow Q i E")]
    public int requiredSpellLevel = 30;

    private MageHUDRoot root;
    private SpellBook book;

    private GameObject rootQ, rootE;
    private Image bgQ, fillQ, bgE, fillE;
    private Text lvlQ, cdQ, lvlE, cdE;

    void Start()
    {
        root = GetComponent(typeof(MageHUDRoot)) as MageHUDRoot;
        book = GetComponent(typeof(SpellBook)) as SpellBook;

        float totalW = (68f * 6f) + (10f * 5f);
        float offset = (totalW * 0.5f) + 72f;

        rootQ = BuildDiamond("Diamond_Q", new Vector2(-offset, 109f), "Q", out bgQ, out fillQ, out lvlQ, out cdQ);
        rootE = BuildDiamond("Diamond_E", new Vector2(offset, 109f), "E", out bgE, out fillE, out lvlE, out cdE);

        UpdateVisibility();
    }

    bool HasAnyEligibleSpell()
    {
        if (book == null || book.knownSpells == null) return false;
        for (int i = 0; i < book.knownSpells.Length; i++)
        {
            if (book.knownSpells[i].currentLevel >= requiredSpellLevel)
                return true;
        }
        return false;
    }

    void Update()
    {
        bool unlocked = HasAnyEligibleSpell();
        if (rootQ != null && rootQ.activeSelf != unlocked) rootQ.SetActive(unlocked);
        if (rootE != null && rootE.activeSelf != unlocked) rootE.SetActive(unlocked);

        if (!unlocked) return;

        RefreshSlot(book.GetEquippedSpellQ(), bgQ, fillQ, lvlQ, cdQ);
        RefreshSlot(book.GetEquippedSpellE(), bgE, fillE, lvlE, cdE);
    }

    void UpdateVisibility()
    {
        bool unlocked = HasAnyEligibleSpell();
        if (rootQ != null) rootQ.SetActive(unlocked);
        if (rootE != null) rootE.SetActive(unlocked);
    }
    GameObject BuildDiamond(string name, Vector2 pos, string keyStr, out Image bg, out Image fill, out Text lvl, out Text cd)
    {
        float size = 56f;
        GameObject box = MakeBox(name, root.HudCanvasTransform, new Vector2(size, size), pos, false);
        box.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

        Image frame = box.AddComponent(typeof(Image)) as Image;
        frame.sprite = root.FlatSprite;
        frame.color = new Color(0.85f, 0.78f, 0.55f, 0.95f);

        float inner = size - 6f;
        GameObject maskObj = MakeBox("Mask", box.transform, new Vector2(inner, inner), Vector2.zero, true);
        bg = maskObj.AddComponent(typeof(Image)) as Image;
        bg.sprite = root.FlatSprite;
        Mask m = maskObj.AddComponent(typeof(Mask)) as Mask;
        m.showMaskGraphic = true;

        float diag = inner * 1.42f;
        GameObject prog = MakeBox("Prog", maskObj.transform, new Vector2(diag, diag), Vector2.zero, true);
        prog.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
        fill = prog.AddComponent(typeof(Image)) as Image;
        fill.sprite = root.FlatSprite;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Vertical;
        fill.fillOrigin = (int)Image.OriginVertical.Bottom;

        GameObject upright = MakeBox("Texts", box.transform, new Vector2(diag, diag), Vector2.zero, true);
        upright.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);

        Text kTxt = AddLabel("Key", upright.transform, new Vector2(30f, 20f), new Vector2(0f, 19f), 12, new Color(1f, 0.95f, 0.75f, 0.95f));
        kTxt.text = keyStr;

        cd = AddLabel("CD", upright.transform, new Vector2(52f, 24f), Vector2.zero, 15, new Color(1f, 0.35f, 0.35f, 1f));
        lvl = AddLabel("Lvl", upright.transform, new Vector2(40f, 22f), new Vector2(0f, -16f), 15, Color.white);

        return box;
    }

    void RefreshSlot(SpellData s, Image bg, Image fill, Text lvl, Text cd)
    {
        if (s == null)
        {
            bg.color = new Color(0.12f, 0.13f, 0.18f, 0.75f);
            fill.fillAmount = 0f;
            cd.text = "";
            lvl.text = "-";
            return;
        }
        bg.color = s.IsOnCooldown ? s.spellColor * 0.22f : s.spellColor * 0.65f;
        cd.text = s.IsOnCooldown ? s.currentCooldown.ToString("F1") : "";
        fill.fillAmount = s.LevelProgressRatio;
        fill.color = s.isBlockedByThreshold ? new Color(1f, 0.9f, 0.4f, 0.75f) : new Color(1f, 1f, 1f, 0.45f);
        lvl.text = $"{s.CurrentTierRoman}·{s.currentLevel}";
    }

    Text AddLabel(string n, Transform p, Vector2 sz, Vector2 pos, int fontSz, Color col)
    {
        GameObject o = MakeBox(n, p, sz, pos, true);
        Text t = o.AddComponent(typeof(Text)) as Text;
        t.font = root.UiFont;
        t.fontSize = fontSz;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = col;
        return t;
    }

    GameObject MakeBox(string n, Transform p, Vector2 sz, Vector2 pos, bool center)
    {
        GameObject o = new GameObject(n);
        o.transform.SetParent(p, false);
        RectTransform r = o.AddComponent(typeof(RectTransform)) as RectTransform;
        r.anchorMin = r.anchorMax = r.pivot = center ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 0f);
        r.sizeDelta = sz;
        r.anchoredPosition = pos;
        return o;
    }
}