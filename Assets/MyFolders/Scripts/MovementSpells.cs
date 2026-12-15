using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(MageStats))]
public class MovementSpells : MonoBehaviour {
    [Header("Zaklêcie 1: Blink (Teleport w przód)")]
    public KeyCode blinkKey = KeyCode.Q;
    public float blinkDistance = 8f;
    public float blinkFocusCost = 20f;
    public Transform cameraTransform;

    [Header("Zaklêcie 2: Magiczna Winda")]
    public KeyCode elevatorKey = KeyCode.E;
    public GameObject elevatorPlatformPrefab;
    public float elevatorSpeed = 2.5f;
    public float elevatorDuration = 8f;
    public float elevatorFocusCost = 25f;

    private CharacterController controller;
    private MageStats stats;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        stats = GetComponent<MageStats>();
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

    void CastBlink()
    {
        if (!stats.TrySpendFocus(blinkFocusCost)) return;

        // Kierunek patrzenia (bez pionu, ¿eby nie wbijaæ siê w ziemiê)
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        float safeDistance = blinkDistance;

        // Sprawdzamy, czy przed nami nie ma œciany (np. TestWall)
        if (Physics.Raycast(transform.position, forward, out RaycastHit hit, blinkDistance))
        {
            safeDistance = Mathf.Max(0f, hit.distance - 0.8f);
        }

        controller.Move(forward * safeDistance);
        Debug.Log($"Blink! Pozosta³e Skupienie: {stats.currentFocus:F1}");
    }

    void CastElevator()
    {
        if (!stats.TrySpendFocus(elevatorFocusCost)) return;

        // Tworzymy platformê dok³adnie pod stopami gracza
        Vector3 spawnPos = transform.position - new Vector3(0f, (controller.height / 2f) + 0.1f, 0f);
        GameObject platform = Instantiate(elevatorPlatformPrefab, spawnPos, Quaternion.identity);

        // Dodajemy platformie ruch w górê i automatyczne znikniêcie po czasie
        MagicElevatorMover mover = platform.AddComponent<MagicElevatorMover>();
        mover.riseSpeed = elevatorSpeed;
        Destroy(platform, elevatorDuration);

        Debug.Log($"Przywo³ano Magiczn¹ Windê! Pozosta³e Skupienie: {stats.currentFocus:F1}");
    }
}

// Pomocnicza klasa unosz¹ca platformê do góry
public class MagicElevatorMover : MonoBehaviour {
    public float riseSpeed = 2.5f;

    void Update()
    {
        transform.Translate(Vector3.up * riseSpeed * Time.deltaTime);
    }
}
