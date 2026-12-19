using UnityEngine;

public class AcademyMagicZone : MonoBehaviour {
    public static AcademyMagicZone Instance { get; private set; }

    [Header("Granice Pola T³umi¹cego Akademii")]
    public float campusRadius = 51f;
    public float trainingZoneMaxY = -400f;
    public bool overrideAllowMagicEverywhere = false;

    [Header("Aktualny Stan (Podgl¹d)")]
    public bool isMagicAllowed = false;

    private MageController playerMage;
    private SpellCaster spellCaster;
    private RuneCaster runeCaster;
    private CombatSpells combatSpells;
    private MovementSpells movementSpells;

    private float warningTimer = 0f;
    private string warningText = "";

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        FindPlayerComponents();
        isMagicAllowed = CheckIfMagicAllowed(playerMage != null ? playerMage.transform.position : Vector3.zero);
        ApplyMagicState(isMagicAllowed);
    }

    private void FindPlayerComponents()
    {
        playerMage = FindFirstObjectByType(typeof(MageController)) as MageController;
        if (playerMage != null)
        {
            spellCaster = playerMage.GetComponent(typeof(SpellCaster)) as SpellCaster;
            runeCaster = playerMage.GetComponent(typeof(RuneCaster)) as RuneCaster;
            combatSpells = playerMage.GetComponent(typeof(CombatSpells)) as CombatSpells;
            movementSpells = playerMage.GetComponent(typeof(MovementSpells)) as MovementSpells;
        }
    }

    private void Update()
    {
        if (playerMage == null)
        {
            FindPlayerComponents();
            if (playerMage == null) return;
        }

        bool allowedNow = CheckIfMagicAllowed(playerMage.transform.position);
        if (allowedNow != isMagicAllowed)
        {
            isMagicAllowed = allowedNow;
            ApplyMagicState(isMagicAllowed);
        }
        else if (!isMagicAllowed)
        {
            ApplyMagicState(false);
        }

        if (!isMagicAllowed && CheckMagicAttemptInput())
        {
            ShowWarning("Pole t³umi¹ce Akademii blokuje formowanie i rzucanie zaklêæ.");
        }

        if (warningTimer > 0f)
        {
            warningTimer -= Time.deltaTime;
        }
    }

    public bool CheckIfMagicAllowed(Vector3 worldPos)
    {
        if (overrideAllowMagicEverywhere) return true;

        // Dopiero g³êboko pod ziemi¹ (Sale Treningowe i Egzaminy na Y = -500) magia dzia³a
        if (worldPos.y <= trainingZoneMaxY) return true;

        // Na powierzchni oraz w sali Dormitorium (Y = -200) wewn¹trz murów -> zakaz magii
        float flatDist = new Vector2(worldPos.x, worldPos.z).magnitude;
        if (flatDist <= campusRadius) return false;

        // Poza murami Akademii -> magia dozwolona
        return true;
    }

    private void ApplyMagicState(bool enabledState)
    {
        if (spellCaster != null && spellCaster.enabled != enabledState) spellCaster.enabled = enabledState;
        if (combatSpells != null && combatSpells.enabled != enabledState) combatSpells.enabled = enabledState;
        if (movementSpells != null && movementSpells.enabled != enabledState) movementSpells.enabled = enabledState;
        if (runeCaster != null && runeCaster.enabled != enabledState) runeCaster.enabled = enabledState;
    }

    private bool CheckMagicAttemptInput()
    {
        if (SummoningWell.IsAnyMenuOpen) return false;
        if (Cursor.visible || Cursor.lockState != CursorLockMode.Locked) return false;

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Alpha2) ||
            Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Alpha4) ||
            Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Q) ||
            Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            return true;
        }
        return false;
    }

    public void ShowWarning(string msg)
    {
        warningText = msg;
        warningTimer = 2.4f;
    }

    private void OnGUI()
    {
        if (warningTimer <= 0f) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 16;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(1f, 0.78f, 0.45f);

        float w = 540f;
        float h = 40f;
        GUI.Box(new Rect((Screen.width - w) * 0.5f, Screen.height * 0.16f, w, h), warningText, style);
    }
}