using System.Collections;
using UnityEngine;

public class SpellBook : MonoBehaviour {
    [Header("Zywioly na pasku 1-6 (Bez poziomowania)")]
    public ElementData[] baseElements;

    [Header("Ksiega Zaklec (Poziomowane 1-99, 4 Tiery, Szkoly Magii)")]
    public SpellData[] knownSpells;

    [Header("Przypisane Duze Zaklecia (Romby Q i E - wymagaja Tier III)")]
    public int equippedSpellIndexQ = -1;
    public int equippedSpellIndexE = -1;

    [Header("Ustawienia Biblioteki")]
    public KeyCode libraryStudyKey = KeyCode.B;

    void Awake()
    {
        SetupDefaultElementsAndSpells();
        ValidateNoMirrorSpells();
    }

    void Update()
    {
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

        knownSpells = new SpellData[7];

        // 0: Przestrzen -> Blink (4 -> 3)
        knownSpells[0] = new SpellData
        {
            spellName = "Blink",
            description = "Natychmiastowo przenosi maga w przestrzeni na krotki dystans w kierunku spojrzenia.",
            school = SpellSchool.SpaceAndWard,
            spellColor = new Color(0.2f, 0.9f, 0.6f),
            focusCost = 20f,
            cooldownDuration = 4.0f,
            castTime = 0.0f,
            runePatternId = "Okrag",
            isUnlocked = true,
            recipeElementIndices = new int[] { 3, 2 }
        };

        // 1: Przestrzen -> Platforma (4 -> 5)
        knownSpells[1] = new SpellData
        {
            spellName = "Platforma",
            description = "Materializuje pod stopami maga zawieszona w powietrzu platforme mocy, umozliwiajaca wspinaczke.",
            school = SpellSchool.SpaceAndWard,
            spellColor = new Color(0.95f, 0.8f, 0.25f),
            focusCost = 25f,
            cooldownDuration = 10.0f,
            castTime = 0.0f,
            runePatternId = "W prawo",
            isUnlocked = true,
            recipeElementIndices = new int[] { 3, 4 }
        };

        // 2: Zniszczenie -> Kula Ognia (1 -> 1)
        knownSpells[2] = new SpellData
        {
            spellName = "Kula Ognia",
            description = "Ciska skoncentrowana kula plomieni zadajaca wysokie obrazenia celom pozbawionym magicznej bariery.",
            school = SpellSchool.Destruction,
            spellColor = new Color(0.95f, 0.3f, 0.1f),
            focusCost = 18f,
            cooldownDuration = 2.5f,
            castTime = 0.0f,
            runePatternId = "Trojkat",
            isUnlocked = true,
            recipeElementIndices = new int[] { 0, 0 }
        };

        // 3: Ochrona -> Lodowa Tarcza (2 -> 5)
        knownSpells[3] = new SpellData
        {
            spellName = "Lodowa Tarcza",
            description = "Otacza maga pancerzem z arktycznego lodu, pochlaniajacym obrazenia fizyczne i magiczne.",
            school = SpellSchool.Protection,
            spellColor = new Color(0.2f, 0.75f, 1f),
            focusCost = 22f,
            cooldownDuration = 8.0f,
            castTime = 0.0f,
            runePatternId = "W dol",
            isUnlocked = true,
            recipeElementIndices = new int[] { 1, 4 }
        };

        // 4: Leczenie -> Oczyszczenie Ciala (2 -> 5 -> 2)
        knownSpells[4] = new SpellData
        {
            spellName = "Oczyszczenie Ciala",
            description = "Przywraca sily witalne i lagodzi zmeczenie organizmu poprzez kojacy splot lodu i bariery.",
            school = SpellSchool.Restoration,
            spellColor = new Color(0.35f, 0.95f, 0.55f),
            focusCost = 28f,
            cooldownDuration = 12.0f,
            castTime = 1.5f,
            isUnlocked = true,
            recipeElementIndices = new int[] { 1, 4, 1 }
        };

        // 5: Iluzja -> Zaslona Cienia (4 -> 3 -> 1)
        knownSpells[5] = new SpellData
        {
            spellName = "Zaslona Cienia",
            description = "Zalamuje swiatlo wokol sylwetki maga, utrudniajac wrogom jego wykrycie.",
            school = SpellSchool.Illusion,
            spellColor = new Color(0.55f, 0.45f, 0.95f),
            focusCost = 24f,
            cooldownDuration = 15.0f,
            castTime = 1.0f,
            isUnlocked = true,
            recipeElementIndices = new int[] { 3, 2, 0 }
        };

        // 6: Klatwy -> Pieczec Ciszy (3 -> 5 -> 1)
        knownSpells[6] = new SpellData
        {
            spellName = "Pieczec Ciszy",
            description = "Narzuca na cel klatwe odbierajaca zdolnosc wymawiania inkantacji i rzucania zaklec.",
            school = SpellSchool.Curses,
            spellColor = new Color(0.75f, 0.18f, 0.35f),
            focusCost = 26f,
            cooldownDuration = 14.0f,
            castTime = 1.0f,
            isUnlocked = true,
            recipeElementIndices = new int[] { 2, 4, 0 }
        };
    }

    public void ValidateNoMirrorSpells()
    {
        if (knownSpells == null) return;
        for (int i = 0; i < knownSpells.Length; i++)
        {
            for (int j = i + 1; j < knownSpells.Length; j++)
            {
                if (IsMirrorRecipe(knownSpells[i].recipeElementIndices, knownSpells[j].recipeElementIndices))
                {
                    Debug.LogWarning("[KSIEGA ZAKLEC] Wykryto lustrzane odbicie sekwencji miedzy '" + knownSpells[i].spellName + "' a '" + knownSpells[j].spellName + "'!");
                }
            }
        }
    }

    private bool IsMirrorRecipe(int[] seqA, int[] seqB)
    {
        if (seqA == null || seqB == null || seqA.Length != seqB.Length || seqA.Length < 2) return false;
        int len = seqA.Length;
        for (int i = 0; i < len; i++)
        {
            if (seqA[i] != seqB[len - 1 - i]) return false;
        }
        return true;
    }

    public int CountUnlockedSpellsInSchool(SpellSchool targetSchool, int minLevel)
    {
        if (knownSpells == null) return 0;
        int count = 0;
        for (int i = 0; i < knownSpells.Length; i++)
        {
            SpellData s = knownSpells[i];
            if (s != null && s.isUnlocked && s.school == targetSchool && s.currentLevel >= minLevel)
            {
                count++;
            }
        }
        return count;
    }

    public bool MeetsUnlockRequirements(SpellData spell)
    {
        if (spell == null) return false;
        if (spell.requiredKnownSpellsCount <= 0) return true;
        int owned = CountUnlockedSpellsInSchool(spell.requiredSchool, spell.requiredMinSpellLevel);
        return owned >= spell.requiredKnownSpellsCount;
    }

    public bool HasAnyTierThreeSpell()
    {
        if (knownSpells == null) return false;
        for (int i = 0; i < knownSpells.Length; i++)
        {
            if (knownSpells[i] != null && knownSpells[i].isUnlocked && knownSpells[i].CanCastByQuickSlot)
            {
                return true;
            }
        }
        return false;
    }

    public SpellData GetSpellByName(string spellName)
    {
        if (knownSpells == null) return null;
        for (int i = 0; i < knownSpells.Length; i++)
        {
            if (knownSpells[i].spellName == spellName) return knownSpells[i];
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
            if (!spell.isUnlocked) continue;
            if (spell.recipeElementIndices == null || spell.recipeElementIndices.Length != queuedElements.Count) continue;

            bool match = true;
            for (int j = 0; j < queuedElements.Count; j++)
            {
                if (spell.recipeElementIndices[j] != (int)queuedElements[j])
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
        if (spell == null || spell.currentLevel >= 99) return;

        if (!spell.isBlockedByThreshold)
        {
            spell.currentLevelCasts++;
            int required = spell.RequiredCastsForNextLevel;

            if (spell.currentLevelCasts >= required)
            {
if (spell.currentLevel < spell.currentLevelCap)
                {
                    spell.currentLevel++;
                    spell.currentLevelCasts = 0;
                    Debug.Log("[AWANS ZAKLECIA] '" + spell.spellName + "' -> Poz. " + spell.currentLevel + "/99 (Tier " + spell.CurrentTierRoman + ")");
                }
                else
                {
                    spell.currentLevelCasts = required;
                    Debug.Log("[PROG TIERU] '" + spell.spellName + "' zatrzymalo sie na poziomie " + spell.currentLevelCap + "! Odwiedz Biblioteke.");
                }
            }
        }
    }
    public void StudyInLibrary()
    {
        if (knownSpells == null) return;
        for (int i = 0; i < knownSpells.Length; i++)
        {
            SpellData spell = knownSpells[i];
            if (spell.isBlockedByThreshold && spell.currentLevelCap < 99)
            {
                spell.currentLevelCap = Mathf.Min(99, spell.currentLevelCap + 30);
                spell.currentLevel++;
                spell.currentLevelCasts = 0;
            }
        }
    }
}