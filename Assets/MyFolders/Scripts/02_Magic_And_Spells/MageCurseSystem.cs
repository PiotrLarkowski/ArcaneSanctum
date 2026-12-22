using UnityEngine;

public class MageCurseSystem : MonoBehaviour {
    public static MageCurseSystem Instance;

    [Header("Klatwy Strefowe Akademii (Automatyczne)")]
    public bool academyMagicSealActive = false;
    public bool librarySilenceCurseActive = false;

    [Header("Klatwy Czasowe z Walki (sekundy)")]
    public float combatMagicSealTimer = 0f;
    public float combatSilenceTimer = 0f;

    public bool HasMagicSeal => academyMagicSealActive || combatMagicSealTimer > 0f;
    public bool HasSilenceCurse => librarySilenceCurseActive || combatSilenceTimer > 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(gameObject);
    }

    private void Update()
    {
        if (combatMagicSealTimer > 0f)
        {
            combatMagicSealTimer = Mathf.Max(0f, combatMagicSealTimer - Time.deltaTime);
        }

        if (combatSilenceTimer > 0f)
        {
            combatSilenceTimer = Mathf.Max(0f, combatSilenceTimer - Time.deltaTime);
        }
    }

    public void SetAcademyMagicSeal(bool active)
    {
        academyMagicSealActive = active;
    }

    public void SetLibrarySilenceCurse(bool active)
    {
        if (librarySilenceCurseActive == active) return;
        librarySilenceCurseActive = active;

        if (active)
        {
            Debug.Log("[KLATWA BIBLIOTEKI] Nalozono Pieczec Ciszy — w murach Biblioteki nie mozesz mowic ani inkantowac.");
        }
        else
        {
            Debug.Log("[KLATWA BIBLIOTEKI] Pieczec Ciszy opadla po opuszczeniu Biblioteki.");
        }
    }

    public void ApplyCombatSilence(float duration)
    {
        combatSilenceTimer = Mathf.Max(combatSilenceTimer, duration);
    }

    public void ApplyCombatMagicSeal(float duration)
    {
        combatMagicSealTimer = Mathf.Max(combatMagicSealTimer, duration);
    }
}