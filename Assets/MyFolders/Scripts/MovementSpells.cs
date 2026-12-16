using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(MageStats))]
[RequireComponent(typeof(SpellBook))]
public class MovementSpells : MonoBehaviour {
    [Header("Zaklecie Q: Blink (Teleport w przod)")]
    public KeyCode blinkKey = KeyCode.Q;
    public string blinkSpellId = "Blink";
    public float baseBlinkDistance = 8f;
    public Transform cameraTransform;

    [Header("Zaklecie E: Platforma (Magiczna Winda)")]
    public KeyCode elevatorKey = KeyCode.E;
    public string elevatorSpellId = "Platforma";
    public GameObject elevatorPlatformPrefab;
    public float baseElevatorSpeed = 2.5f;
    public float baseElevatorDuration = 8f;

    private CharacterController controller;
    private MageStats stats;
    private SpellBook spellBook;

    void Start()
    {
        controller = GetComponent(typeof(CharacterController)) as CharacterController;
        stats = GetComponent(typeof(MageStats)) as MageStats;
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
    }

    void Update()
    {
        if (Input.GetKeyDown(blinkKey))
        {
            CastBlink();
        }

        if (Input.GetKeyDown(elevatorKey))
        {
            CastElevator();
        }
    }

    public bool CastBlink()
    {
        float cost = 20f;
        int spellLevel = 1;
        SpellData data = null;

        if (spellBook != null)
        {
            data = spellBook.GetSpellByName(blinkSpellId);
            if (data == null) data = spellBook.GetEquippedSpellQ();

            if (data != null)
            {
                cost = data.GetEffectiveFocusCost();
                spellLevel = data.currentLevel;
            }
        }

        if (!stats.TrySpendFocus(cost)) return false;

        float finalDistance = baseBlinkDistance + (spellLevel - 1) * 0.5f;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        float safeDistance = finalDistance;

        if (Physics.Raycast(transform.position, forward, out RaycastHit hit, finalDistance))
        {
            safeDistance = Mathf.Max(0f, hit.distance - 0.8f);
        }

        controller.Move(forward * safeDistance);

        if (spellBook != null && data != null)
        {
            spellBook.AdvanceSpellProgress(data);
        }

        Debug.Log($"[Blink Poz. {spellLevel}] Teleportowano o {safeDistance:F1}m. Skupienie: {stats.currentFocus:F1}");
        return true;
    }

    public bool CastElevator()
    {
        float cost = 25f;
        int spellLevel = 1;
        SpellData data = null;

        if (spellBook != null)
        {
            data = spellBook.GetSpellByName(elevatorSpellId);
            if (data == null) data = spellBook.GetEquippedSpellE();

            if (data != null)
            {
                cost = data.GetEffectiveFocusCost();
                spellLevel = data.currentLevel;
            }
        }

        if (!stats.TrySpendFocus(cost)) return false;

        float finalDuration = baseElevatorDuration + (spellLevel - 1) * 1f;

        Vector3 spawnPos = transform.position - new Vector3(0f, (controller.height / 2f) + 0.1f, 0f);
        GameObject platform = Instantiate(elevatorPlatformPrefab, spawnPos, Quaternion.identity);

        MagicElevatorMover mover = platform.AddComponent(typeof(MagicElevatorMover)) as MagicElevatorMover;
        mover.riseSpeed = baseElevatorSpeed;
        Destroy(platform, finalDuration);

        if (spellBook != null && data != null)
        {
            spellBook.AdvanceSpellProgress(data);
        }

        Debug.Log($"[Platforma Poz. {spellLevel}] Przywolano platforme na {finalDuration:F0}s. Skupienie: {stats.currentFocus:F1}");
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
