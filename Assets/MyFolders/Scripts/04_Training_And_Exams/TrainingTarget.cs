using UnityEngine;

public class TrainingTarget : MonoBehaviour {
    [Header("Statystyki Celu Testowego")]
    public string targetName = "Krysztal Treningowy";
    public float maxBarrier = 100f;
    public float maxHealth = 200f;

    [Header("Mnozniki Obrazen (Styl Empire at War)")]
    public float thermalBarrierMultiplier = 0.5f;
    public float thermalHealthMultiplier = 1.0f;

    [Header("Regeneracja po walce")]
    public float resetDelay = 4f;

    private float currentBarrier;
    private float currentHealth;
    private float timeSinceLastHit = 0f;
    private bool needsReset = false;

    private GameObject barrierAura;
    private TextMesh statusLabel;
    private string lastHitInfo = "Gotowy do testow";

    void Start()
    {
        currentBarrier = maxBarrier;
        currentHealth = maxHealth;

        CreateBarrierVisual();
        CreateStatusLabel();
        UpdateVisuals();
    }

    void Update()
    {
        if (needsReset)
        {
            timeSinceLastHit += Time.deltaTime;
            if (timeSinceLastHit >= resetDelay)
            {
                currentBarrier = maxBarrier;
                currentHealth = maxHealth;
                needsReset = false;
                lastHitInfo = "Zregenerowano (100%)";
                UpdateVisuals();
            }
        }

        if (statusLabel != null && Camera.main != null)
        {
            Vector3 dirToCam = statusLabel.transform.position - Camera.main.transform.position;
            statusLabel.transform.rotation = Quaternion.LookRotation(dirToCam);
        }

        if (barrierAura != null && barrierAura.activeSelf)
        {
            barrierAura.transform.Rotate(Vector3.up * 25f * Time.deltaTime);
        }
    }

    public void TakeThermalDamage(float rawDamage)
    {
        timeSinceLastHit = 0f;
        needsReset = true;

        float barrierDamageDealt = 0f;
        float healthDamageDealt = 0f;

        if (currentBarrier > 0f)
        {
            float effectiveToBarrier = rawDamage * thermalBarrierMultiplier;
            if (effectiveToBarrier <= currentBarrier)
            {
                currentBarrier -= effectiveToBarrier;
                barrierDamageDealt = effectiveToBarrier;
            }
            else
            {
                float ratioUsed = currentBarrier / effectiveToBarrier;
                barrierDamageDealt = currentBarrier;
                currentBarrier = 0f;

                float remainingRaw = rawDamage * (1f - ratioUsed);
                healthDamageDealt = remainingRaw * thermalHealthMultiplier;
                currentHealth = Mathf.Max(0f, currentHealth - healthDamageDealt);
            }
        }
        else
        {
            healthDamageDealt = rawDamage * thermalHealthMultiplier;
            currentHealth = Mathf.Max(0f, currentHealth - healthDamageDealt);
        }

        lastHitInfo = $"Ostatni cios: -{barrierDamageDealt:F1} Bariery | -{healthDamageDealt:F1} Zycia";
        Debug.Log($"[{targetName}] {lastHitInfo} (Pozostalo: Bariera {currentBarrier:F0}/{maxBarrier:F0}, Zycie {currentHealth:F0}/{maxHealth:F0})");

        UpdateVisuals();
    }
    void CreateBarrierVisual()
    {
        if (maxBarrier <= 0f) return;

        barrierAura = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        barrierAura.name = "Target_BarrierAura";
        barrierAura.transform.SetParent(transform, false);
        barrierAura.transform.localPosition = Vector3.zero;
        barrierAura.transform.localScale = new Vector3(1.55f, 1.55f, 1.55f);

        Collider col = barrierAura.GetComponent(typeof(Collider)) as Collider;
        if (col != null) Destroy(col);

        Renderer rend = barrierAura.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.color = new Color(0.2f, 0.7f, 1f, 0.22f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.15f, 0.6f, 1f) * 1.2f);
            rend.material = mat;
        }
    }

    void CreateStatusLabel()
    {
        GameObject labelObj = new GameObject("Target_StatusLabel");
        labelObj.transform.SetParent(transform, false);
        labelObj.transform.localPosition = new Vector3(0f, 1.65f, 0f);

        statusLabel = labelObj.AddComponent(typeof(TextMesh)) as TextMesh;
        statusLabel.alignment = TextAlignment.Center;
        statusLabel.anchor = TextAnchor.LowerCenter;
        statusLabel.characterSize = 0.08f;
        statusLabel.fontSize = 36;
        statusLabel.color = new Color(0.95f, 0.95f, 1f, 1f);
    }

    void UpdateVisuals()
    {
        if (barrierAura != null)
        {
            barrierAura.SetActive(currentBarrier > 0f);
        }

        if (statusLabel != null)
        {
            statusLabel.text =
                $"{targetName}\n" +
                $"Bariera: {currentBarrier:F0} / {maxBarrier:F0}\n" +
                $"Zycie: {currentHealth:F0} / {maxHealth:F0}\n" +
                $"[{lastHitInfo}]";
        }
    }
}