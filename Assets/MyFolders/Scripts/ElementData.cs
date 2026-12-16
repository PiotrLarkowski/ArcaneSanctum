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
    [Tooltip("Indeksy zywiolow (0=Ogien, 1=Lod, 2=Blyskawica, 3=Przestrzen, 4=Bariera, 5=Piorun)")]
    public int[] recipeElementIndices;

    [Header("Progresja Zaklecia (Skala 1-9)")]
    [Range(1, 9)] public int currentLevel = 1;
    [Range(0f, 1f)] public float levelProgress = 0f;
    public float xpPerCast = 0.25f;

    [Header("System Progow i Biblioteki")]
    public int currentLevelCap = 3;
    public bool isBlockedByThreshold => currentLevel >= currentLevelCap && levelProgress >= 1f;

    public float GetEffectiveFocusCost()
    {
        return focusCost * Mathf.Max(0.5f, 1f - (currentLevel - 1) * 0.04f);
    }
}