using UnityEngine;

public enum SpellSchool {
    Destruction,    // Zniszczenie
    Restoration,    // Leczenie
    Illusion,       // Iluzja
    Curses,         // Klatwy
    Protection,     // Ochrona (tarcze i bariery)
    SpaceAndWard    // Przestrzen
}

[System.Serializable]
public class ElementData {
    public string elementName;
    public Color elementColor;
    public float baseFocusCost = 10f;
}

[System.Serializable]
public class SpellData {
    [TextArea(2, 4)] public string description = "";

    [Header("Tozsamosc i Szkola Magii")]
    public string spellName;
    public SpellSchool school = SpellSchool.Destruction;
    public Color spellColor;

    [Header("Parametry Rzucania (Poziom 1)")]
    public float focusCost = 20f;
    [Tooltip("Bazowy czas odnowienia zaklecia w sekundach (skaluje sie do -50% na poz. 99)")]
    public float cooldownDuration = 3f;
    [Tooltip("Czas inkantacji/rzucania w sekundach (0 = natychmiastowe)")]
    public float castTime = 0f;
    [HideInInspector] public float currentCooldown = 0f;

    [Header("Sekwencja Zywiolow i Runa")]
    [Tooltip("Kolejnosc ma znaczenie: (0=Ogien, 1=Lod, 2=Blyskawica, 3=Przestrzen, 4=Bariera, 5=Piorun)")]
    public int[] recipeElementIndices;
    public string runePatternId = "";

    [Header("Odblokowanie i Wymagania Szkoly Magii")]
    public bool isUnlocked = true;
    public SpellSchool requiredSchool = SpellSchool.Destruction;
    public int requiredKnownSpellsCount = 0;
    public int requiredMinSpellLevel = 1;

    [Header("Progresja Zaklecia (Skala 1-99, 4 Tiery)")]
    [Range(1, 99)] public int currentLevel = 1;
    public int currentLevelCasts = 0;

    [Header("System Progow Tierow i Biblioteki")]
    public int currentLevelCap = 30;

    public float GetLevelEfficiencyMultiplier()
    {
        float progress = Mathf.Clamp01((currentLevel - 1) / 98f);
        return 1f - (progress * 0.5f);
    }

    public int CurrentTier
    {
        get
        {
            if (currentLevel <= 30) return 1;
            if (currentLevel <= 60) return 2;
            if (currentLevel <= 90) return 3;
            return 4;
        }
    }

    public string CurrentTierRoman
    {
        get
        {
            int t = CurrentTier;
            if (t == 1) return "I";
            if (t == 2) return "II";
            if (t == 3) return "III";
            return "IV";
        }
    }

    // Tier II (31+) odblokowuje rysowanie runy PPM
    public bool CanCastByRune => CurrentTier >= 2;

    // Tier III (61+) odblokowuje szybkie rzucanie z rombow Q/E
    public bool CanCastByQuickSlot => CurrentTier >= 3;

    public int RequiredCastsForNextLevel
    {
        get
        {
            if (currentLevel >= 99) return 1;
            return Mathf.Max(2, Mathf.RoundToInt(2f * Mathf.Pow(1.115f, currentLevel - 1)));
        }
    }

    public float LevelProgressRatio
    {
        get
        {
            if (currentLevel >= 99) return 1f;
            int req = RequiredCastsForNextLevel;
            return Mathf.Clamp01((float)currentLevelCasts / req);
        }
    }

    public bool isBlockedByThreshold => currentLevel >= currentLevelCap && currentLevel < 99 && currentLevelCasts >= RequiredCastsForNextLevel;
    public bool IsOnCooldown => currentCooldown > 0f;

    public float GetEffectiveFocusCost()
    {
        return focusCost * GetLevelEfficiencyMultiplier();
    }
    public float GetEffectiveCooldown()
    {
        return cooldownDuration * GetLevelEfficiencyMultiplier();
    }
    public float GetEffectiveCastTime()
    {
        return castTime * GetLevelEfficiencyMultiplier();
    }

    public void TriggerCooldown()
    {
        currentCooldown = cooldownDuration * GetLevelEfficiencyMultiplier();
    }

    public void UpdateCooldown(float deltaTime)
    {
        if (currentCooldown > 0f)
        {
            currentCooldown -= deltaTime;
            if (currentCooldown < 0f) currentCooldown = 0f;
        }
    }
}