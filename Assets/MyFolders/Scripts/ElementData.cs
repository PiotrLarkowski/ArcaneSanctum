using UnityEngine;

[System.Serializable]
public class ElementData {
    public string elementName;
    public Color elementColor;
    public float baseFocusCost = 10f;
}

[System.Serializable]
public class SpellData {
    public string spellName;
    public Color spellColor;
    public float focusCost = 20f;
    [Tooltip("Staly, nieprzyspieszalny czas odnowienia zaklecia w sekundach")]
    public float cooldownDuration = 3f;
    [HideInInspector] public float currentCooldown = 0f;

    [Tooltip("Indeksy zywiolow (0=Ogien, 1=Lod, 2=Blyskawica, 3=Przestrzen, 4=Bariera, 5=Piorun)")]
    public int[] recipeElementIndices;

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

    // Postep geometryczny wymaganych rzucen na kolejny poziom (startuje od 2)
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

    // Wyzszy poziom zmniejsza wylacznie koszt Skupienia (od 100% na poz. 1 do 20% na poz. 99)
    public float GetEffectiveFocusCost()
    {
        return focusCost * GetLevelEfficiencyMultiplier();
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