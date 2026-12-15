using UnityEngine;

public class MageStats : MonoBehaviour {
    [Header("Skupienie (Energia Maga)")]
    public float maxFocus = 100f;
    public float currentFocus = 100f;
    public float baseRegenRate = 8f; // Ile Skupienia odnawia siê na sekundê

    [Header("Ukryte Statystyki Przetrwania (Styl 7 Days to Die)")]
    [Range(0f, 100f)] public float warmth = 100f;   // 100 = ciep³o, 0 = wyziêbienie
    [Range(0f, 100f)] public float wetness = 0f;    // 0 = sucho, 100 = przemoczony
    [Range(0f, 100f)] public float hunger = 100f;   // 100 = najedzony, 0 = g³ód

    void Update()
    {
        RegenerateFocus();
    }

    void RegenerateFocus()
    {
        if (currentFocus < maxFocus)
        {
            // Mno¿nik regeneracji zale¿ny od stanu organizmu (zimno i przemoczenie spowalniaj¹)
            float conditionMultiplier = 1f;
            if (warmth < 40f) conditionMultiplier -= 0.3f;
            if (wetness > 50f) conditionMultiplier -= 0.3f;
            if (hunger < 30f) conditionMultiplier -= 0.2f;

            conditionMultiplier = Mathf.Clamp(conditionMultiplier, 0.1f, 1.5f);

            currentFocus += baseRegenRate * conditionMultiplier * Time.deltaTime;
            currentFocus = Mathf.Clamp(currentFocus, 0f, maxFocus);
        }
    }

    // Sprawdza, czy mag ma wystarczaj¹co Skupienia i je zu¿ywa
    public bool TrySpendFocus(float amount)
    {
        if (currentFocus >= amount)
        {
            currentFocus -= amount;
            return true;
        }
        Debug.Log("Za ma³o Skupienia! Musisz odpocz¹æ lub ogrzaæ organizm.");
        return false;
    }
}
