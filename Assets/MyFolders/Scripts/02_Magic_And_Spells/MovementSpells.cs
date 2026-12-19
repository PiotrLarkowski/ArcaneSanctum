using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(MageStats))]
[RequireComponent(typeof(SpellBook))]
public class MovementSpells : MonoBehaviour {
    [Header("Zaklecie Q (Romb Lewy - wymaga Tier III)")]
    public KeyCode spellKeyQ = KeyCode.Q;
    public float baseBlinkDistance = 8f;
    public Transform cameraTransform;

    [Header("Zaklecie E (Romb Prawy - wymaga Tier III)")]
    public KeyCode spellKeyE = KeyCode.E;
    public GameObject elevatorPlatformPrefab;
    public float baseElevatorSpeed = 2.5f;
    public float baseElevatorDuration = 8f;

    private CharacterController controller;
    private MageStats stats;
    private SpellBook spellBook;
    private CombatSpells combatSpells;

    void Start()
    {
        controller = GetComponent(typeof(CharacterController)) as CharacterController;
        stats = GetComponent(typeof(MageStats)) as MageStats;
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
        combatSpells = GetComponent(typeof(CombatSpells)) as CombatSpells;
    }

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (Input.GetKeyDown(spellKeyQ) && spellBook != null)
        {
            CastSpellByData(spellBook.GetEquippedSpellQ());
        }

        if (Input.GetKeyDown(spellKeyE) && spellBook != null)
        {
            CastSpellByData(spellBook.GetEquippedSpellE());
        }
    }

    public void CastSpellByData(SpellData data)
    {
        if (data == null) return;

        if (!data.CanCastByQuickSlot)
        {
            Debug.Log($"[TIER ZABLOKOWANY] '{data.spellName}' wymaga Tieru III (poz. 61+), aby rzucac je ze skrotu Q/E!");
            return;
        }

        if (data.IsOnCooldown)
        {
            Debug.Log($"[COOLDOWN] Zaklecie '{data.spellName}' odnawia sie jeszcze przez {data.currentCooldown:F1}s.");
            return;
        }

        if (data.spellName == "Blink")
        {
            CastBlink();
        }
        else if (data.spellName == "Platforma" || data.spellName == "Magiczna Winda")
        {
            CastElevator();
        }
        else if (data.spellName == "Kula Ognia" && combatSpells != null)
        {
            combatSpells.CastFireball();
        }
        else if (data.spellName == "Lodowa Tarcza" && combatSpells != null)
        {
            combatSpells.CastIceShield();
        }
    }

    public bool CastBlink()
    {
        float cost = 20f;
        int spellLevel = 1;
        SpellData data = null;

        if (spellBook != null)
        {
            data = spellBook.GetSpellByName("Blink");
            if (data != null)
            {
                if (data.IsOnCooldown)
                {
                    Debug.Log($"[COOLDOWN] 'Blink' odnawia sie jeszcze przez {data.currentCooldown:F1}s.");
                    return false;
                }
                cost = data.GetEffectiveFocusCost();
                spellLevel = data.currentLevel;
            }
        }

        if (!stats.TrySpendFocus(cost)) return false;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        float safeDistance = baseBlinkDistance;

        if (Physics.Raycast(transform.position, forward, out RaycastHit hit, baseBlinkDistance))
        {
            safeDistance = Mathf.Max(0f, hit.distance - 0.8f);
        }

        controller.Move(forward * safeDistance);

        if (spellBook != null && data != null)
        {
            data.TriggerCooldown();
            spellBook.AdvanceSpellProgress(data);
        }

        Debug.Log($"[Blink Poz. {spellLevel} | Tier {data.CurrentTierRoman}] Teleportowano o {safeDistance:F1}m (Koszt: {cost:F1}).");
        return true;
    }

    public bool CastElevator()
    {
        float cost = 25f;
        int spellLevel = 1;
        SpellData data = null;

        if (spellBook != null)
        {
            data = spellBook.GetSpellByName("Platforma");
            if (data == null) data = spellBook.GetSpellByName("Magiczna Winda");

            if (data != null)
            {
                if (data.IsOnCooldown)
                {
                    Debug.Log($"[COOLDOWN] 'Platforma' odnawia sie jeszcze przez {data.currentCooldown:F1}s.");
                    return false;
                }
                cost = data.GetEffectiveFocusCost();
                spellLevel = data.currentLevel;
            }
        }

        if (!stats.TrySpendFocus(cost)) return false;

        Vector3 spawnPos = transform.position - new Vector3(0f, (controller.height / 2f) + 0.1f, 0f);
        GameObject platform = Instantiate(elevatorPlatformPrefab, spawnPos, Quaternion.identity);

        MagicElevatorMover mover = platform.AddComponent(typeof(MagicElevatorMover)) as MagicElevatorMover;
        mover.riseSpeed = baseElevatorSpeed;
        Destroy(platform, baseElevatorDuration);

        if (spellBook != null && data != null)
        {
            data.TriggerCooldown();
            spellBook.AdvanceSpellProgress(data);
        }

        Debug.Log($"[Platforma Poz. {spellLevel} | Tier {data.CurrentTierRoman}] Przywolano platforme na {baseElevatorDuration:F0}s (Koszt: {cost:F1}).");
        return true;
    }
}

public class MagicElevatorMover : MonoBehaviour {
    public float riseSpeed = 2.5f;

    void Update()
    {
        transform.Translate(Vector3.up * riseSpeed * Time.deltaTime);
    }
}