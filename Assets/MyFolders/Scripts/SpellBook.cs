using System.Collections;
using UnityEngine;

public class SpellBook : MonoBehaviour {
    [Header("Zywioly na pasku 1-6 (Bez poziomowania)")]
    public ElementData[] baseElements;

    [Header("Ksiega Zaklec (Poziomowane 1-9)")]
    public SpellData[] knownSpells;

    [Header("Przypisane Duze Zaklecia (Romby Q i E)")]
    public int equippedSpellIndexQ = 0; // Domyslnie Blink
    public int equippedSpellIndexE = 1; // Domyslnie Platforma

    [Header("Ustawienia Biblioteki")]
    public KeyCode libraryStudyKey = KeyCode.B;

    void Awake()
    {
        SetupDefaultElementsAndSpells();
    }

    void Update()
    {
        // Odliczanie indywidualnych cooldownow wszystkich zaklec
        if (knownSpells != null)
        {
            for (int i = 0; i < knownSpells.Length; i++)
            {
                if (knownSpells[i] != null)
                {
                    knownSpells[i].UpdateCooldown(Time.deltaTime);
                }
            }
        }

        if (Input.GetKeyDown(libraryStudyKey))
        {
            StudyInLibrary();
        }
    }

    public void SetupDefaultElementsAndSpells()
    {
        baseElements = new ElementData[6];
        baseElements[0] = new ElementData { elementName = "Ogien", elementColor = new Color(0.95f, 0.3f, 0.1f), baseFocusCost = 8f };
        baseElements[1] = new ElementData { elementName = "Lod", elementColor = new Color(0.2f, 0.75f, 1f), baseFocusCost = 10f };
        baseElements[2] = new ElementData { elementName = "Blyskawica", elementColor = new Color(0.65f, 0.35f, 1f), baseFocusCost = 12f };
        baseElements[3] = new ElementData { elementName = "Przestrzen", elementColor = new Color(0.2f, 0.9f, 0.6f), baseFocusCost = 14f };
        baseElements[4] = new ElementData { elementName = "Bariera", elementColor = new Color(1f, 0.85f, 0.2f), baseFocusCost = 16f };
        baseElements[5] = new ElementData { elementName = "Piorun", elementColor = new Color(0.95f, 0.95f, 1f), baseFocusCost = 25f };

        knownSpells = new SpellData[4];

        // 0: Blink -> klawisze 4 + 3 (Cooldown: 4.0s)
        knownSpells[0] = new SpellData
        {
            spellName = "Blink",
            spellColor = new Color(0.2f, 0.9f, 0.6f),
            focusCost = 20f,
            cooldownDuration = 4.0f,
            recipeElementIndices = new int[] { 3, 2 },
            xpPerCast = 0.34f
        };

        // 1: Platforma -> klawisze 4 + 5 (Cooldown: 10.0s)
        knownSpells[1] = new SpellData
        {
            spellName = "Platforma",
            spellColor = new Color(0.95f, 0.8f, 0.25f),
            focusCost = 25f,
            cooldownDuration = 10.0f,
            recipeElementIndices = new int[] { 3, 4 },
            xpPerCast = 0.34f
        };

        // 2: Kula Ognia -> klawisze 1 + 1 (Cooldown: 2.5s)
        knownSpells[2] = new SpellData
        {
            spellName = "Kula Ognia",
            spellColor = new Color(0.95f, 0.3f, 0.1f),
            focusCost = 18f,
            cooldownDuration = 2.5f,
            recipeElementIndices = new int[] { 0, 0 },
            xpPerCast = 0.25f
        };

        // 3: Lodowa Tarcza -> klawisze 2 + 5 (Cooldown: 8.0s)
        knownSpells[3] = new SpellData
        {
            spellName = "Lodowa Tarcza",
            spellColor = new Color(0.2f, 0.75f, 1f),
            focusCost = 22f,
            cooldownDuration = 8.0f,
            recipeElementIndices = new int[] { 1, 4 },
            xpPerCast = 0.25f
        };
    }

    public SpellData GetSpellByName(string spellName)
    {
        if (knownSpells == null) return null;
        for (int i = 0; i < knownSpells.Length; i++)
        {
            if (knownSpells[i].spellName == spellName)
            {
                return knownSpells[i];
            }
        }
        return null;
    }

    public SpellData GetEquippedSpellQ()
    {
        if (knownSpells == null || equippedSpellIndexQ < 0 || equippedSpellIndexQ >= knownSpells.Length) return null;
        return knownSpells[equippedSpellIndexQ];
    }

    public SpellData GetEquippedSpellE()
    {
        if (knownSpells == null || equippedSpellIndexE < 0 || equippedSpellIndexE >= knownSpells.Length) return null;
        return knownSpells[equippedSpellIndexE];
    }

    public SpellData FindMatchingSpellRecipe(ArrayList queuedElements)
    {
        if (knownSpells == null || queuedElements == null || queuedElements.Count == 0) return null;

        for (int i = 0; i < knownSpells.Length; i++)
        {
            SpellData spell = knownSpells[i];
            if (spell.recipeElementIndices == null || spell.recipeElementIndices.Length != queuedElements.Count)
                continue;

            bool match = true;
            for (int j = 0; j < queuedElements.Count; j++)
            {
                int queuedIdx = (int)queuedElements[j];
                if (spell.recipeElementIndices[j] != queuedIdx)
                {
                    match = false;
                    break;
                }
            }

            if (match) return spell;
        }
        return null;
    }

    public void AdvanceSpellProgress(SpellData spell)
    {
        if (spell == null) return;

        if (spell.currentLevel < 9 && !spell.isBlockedByThreshold)
        {
            spell.levelProgress += spell.xpPerCast;

            if (spell.levelProgress >= 1f)
            {
                if (spell.currentLevel < spell.currentLevelCap)
                {
                    spell.currentLevel++;
                    spell.levelProgress = 0f;
                    Debug.Log($"[AWANS ZAKLECIA] '{spell.spellName}' osiagnelo poziom {spell.currentLevel}!");
                }
                else
                {
                    spell.levelProgress = 1f;
                    Debug.Log($"[PROG] '{spell.spellName}' zatrzymalo sie na progu poziomu {spell.currentLevelCap}! Odwiedz Biblioteke (klawisz B).");
                }
            }
        }
    }

    public void StudyInLibrary()
    {
        if (knownSpells == null) return;
        int unlockedCount = 0;

        for (int i = 0; i < knownSpells.Length; i++)
        {
            SpellData spell = knownSpells[i];
            if (spell.isBlockedByThreshold && spell.currentLevelCap < 9)
            {
                spell.currentLevelCap = Mathf.Min(9, spell.currentLevelCap + 3);
                spell.currentLevel++;
                spell.levelProgress = 0f;
                unlockedCount++;
            }
        }

        if (unlockedCount > 0)
            Debug.Log($"[BIBLIOTEKA] Sesja studiow zakonczona! Przelamano prog i awansowano {unlockedCount} zaklec.");
        else
            Debug.Log("[BIBLIOTEKA] Zadne zaklecie nie osiagnelo jeszcze progu wymaganego do studiow.");
    }
}