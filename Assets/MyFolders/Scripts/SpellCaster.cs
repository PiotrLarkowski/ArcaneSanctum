
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MageStats))]
[RequireComponent(typeof(SpellBook))]
public class SpellCaster : MonoBehaviour {
    [Header("Ustawienia Splatania")]
    public int maxElementsInCombo = 5;

    private ArrayList queuedElements = new ArrayList();

    private MageStats mageStats;
    private SpellBook spellBook;
    private MovementSpells movementSpells;
    private CombatSpells combatSpells;

    public ArrayList QueuedElements => queuedElements;

    void Start()
    {
        mageStats = GetComponent(typeof(MageStats)) as MageStats;
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
        movementSpells = GetComponent(typeof(MovementSpells)) as MovementSpells;
        combatSpells = GetComponent(typeof(CombatSpells)) as CombatSpells;
    }

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;
        if (spellBook == null || spellBook.baseElements == null) return;

        for (int i = 0; i < 6 && i < spellBook.baseElements.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                AddElementToCombo(i);
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(2))
        {
            queuedElements.Clear();
            Debug.Log("Zresetowano kolejke zywiolow.");
        }

        if (Input.GetMouseButtonDown(0))
        {
            CastQueuedCombo();
        }
    }

    void AddElementToCombo(int elementIndex)
    {
        if (queuedElements.Count < maxElementsInCombo)
        {
            queuedElements.Add(elementIndex);
        }
        else
        {
            Debug.Log("Osiagnieto limit 5 zywiolow w kolejce! Uzyj LPM lub Spacji.");
        }
    }

    public SpellData GetMatchedSpell()
    {
        if (spellBook == null) return null;
        return spellBook.FindMatchingSpellRecipe(queuedElements);
    }

    public float CalculateQueuedFocusCost()
    {
        if (queuedElements.Count == 0 || spellBook == null) return 0f;

        SpellData matchedSpell = GetMatchedSpell();
        if (matchedSpell != null)
        {
            return matchedSpell.GetEffectiveFocusCost();
        }

        float totalCost = 0f;
        for (int i = 0; i < queuedElements.Count; i++)
        {
            int idx = (int)queuedElements[i];
            totalCost += spellBook.baseElements[idx].baseFocusCost;
        }
        return totalCost;
    }

    void CastQueuedCombo()
    {
        if (queuedElements.Count == 0) return;

        SpellData matchedSpell = GetMatchedSpell();

        if (matchedSpell != null)
        {
            if (matchedSpell.IsOnCooldown)
            {
                Debug.Log($"[COOLDOWN] Zaklecie '{matchedSpell.spellName}' odnawia sie jeszcze przez {matchedSpell.currentCooldown:F1}s.");
                return;
            }

            if (matchedSpell.spellName == "Blink" && movementSpells != null)
            {
                if (movementSpells.CastBlink()) queuedElements.Clear();
                return;
            }
            if ((matchedSpell.spellName == "Platforma" || matchedSpell.spellName == "Magiczna Winda") && movementSpells != null)
            {
                if (movementSpells.CastElevator()) queuedElements.Clear();
                return;
            }
            if (matchedSpell.spellName == "Kula Ognia" && combatSpells != null)
            {
                if (combatSpells.CastFireball()) queuedElements.Clear();
                return;
            }
            if (matchedSpell.spellName == "Lodowa Tarcza" && combatSpells != null)
            {
                if (combatSpells.CastIceShield()) queuedElements.Clear();
                return;
            }

            float spellCost = matchedSpell.GetEffectiveFocusCost();
            if (!mageStats.TrySpendFocus(spellCost)) return;

            matchedSpell.TriggerCooldown();
            spellBook.AdvanceSpellProgress(matchedSpell);
            queuedElements.Clear();
            return;
        }

        float rawCost = CalculateQueuedFocusCost();
        if (!mageStats.TrySpendFocus(rawCost)) return;

        string[] names = new string[queuedElements.Count];
        for (int i = 0; i < queuedElements.Count; i++)
        {
            names[i] = spellBook.baseElements[(int)queuedElements[i]].elementName;
        }

        Debug.Log($"[LPM - SUROWE ZYWIOLY] Wyzwolono nieuformowana energie: {string.Join(" + ", names)} | Koszt: {rawCost:F1}");
        queuedElements.Clear();
    }
}