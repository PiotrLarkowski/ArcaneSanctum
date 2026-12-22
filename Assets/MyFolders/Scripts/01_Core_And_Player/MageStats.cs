using UnityEngine;

public class MageStats : MonoBehaviour {
    [Header("Skupienie (Energia Maga)")]
    public float maxFocus = 100f;
    public float currentFocus = 100f;
    public float baseRegenRate = 8f;

    [Header("Glowne Fiolki Przetrwania (0 = wyczerpanie, 100 = pelnia)")]
    [Range(0f, 100f)] public float stamina = 100f;
    [Range(0f, 100f)] public float hunger = 100f;
    [Range(0f, 100f)] public float thirst = 100f;

    [Header("Ukryte Statystyki Srodowiskowe")]
    [Range(0f, 100f)] public float warmth = 100f;
    [Range(0f, 100f)] public float wetness = 0f;

    [Header("Tempo Zuzycia (na sekunde oraz na czar)")]
    public float staminaDrainIdle = 0.01f;
    public float staminaDrainMoving = 0.45f;
    public float spellCastStaminaCost = 0.05f;
    public float hungerDrainRate = 0.25f;
    public float thirstDrainRate = 0.40f;

    [Header("Testowy Klawisz Regeneracji (Odpoczynek / Posilek)")]
    public KeyCode testRestoreKey = KeyCode.H;

    void Update()
    {
        UpdateSurvivalNeeds();
        RegenerateFocus();

        if (Input.GetKeyDown(testRestoreKey))
        {
            RestoreAllSurvivalStats();
        }
    }

    void UpdateSurvivalNeeds()
    {
        bool isMoving = Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f;
        float currentStaminaDrain = isMoving ? staminaDrainMoving : staminaDrainIdle;

        stamina = Mathf.Clamp(stamina - currentStaminaDrain * Time.deltaTime, 0f, 100f);
        hunger = Mathf.Clamp(hunger - hungerDrainRate * Time.deltaTime, 0f, 100f);
        thirst = Mathf.Clamp(thirst - thirstDrainRate * Time.deltaTime, 0f, 100f);
    }

    void RegenerateFocus()
    {
        if (currentFocus < maxFocus)
        {
            float conditionMultiplier = 1f;

            if (stamina < 30f) conditionMultiplier -= 0.25f;
            if (hunger < 30f) conditionMultiplier -= 0.25f;
            if (thirst < 30f) conditionMultiplier -= 0.30f;
            if (warmth < 40f) conditionMultiplier -= 0.20f;
            if (wetness > 50f) conditionMultiplier -= 0.20f;

            conditionMultiplier = Mathf.Clamp(conditionMultiplier, 0.1f, 1.5f);

            currentFocus += baseRegenRate * conditionMultiplier * Time.deltaTime;
            currentFocus = Mathf.Clamp(currentFocus, 0f, maxFocus);
        }
    }

    public bool TrySpendFocus(float amount)
    {
        if (currentFocus >= amount)
        {
            currentFocus -= amount;
            stamina = Mathf.Clamp(stamina - spellCastStaminaCost, 0f, 100f);
            return true;
        }
        Debug.Log("Za malo Skupienia! Musisz odpoczac lub uzupelnic fiolki przetrwania.");
        return false;
    }

    public void RestoreAllSurvivalStats()
    {
        stamina = 100f;
        hunger = 100f;
        thirst = 100f;
        Debug.Log("[PRZETRWANIE] Uzupelniono Zmeczenie, Glod i Pragnienie do 100%.");
    }
}