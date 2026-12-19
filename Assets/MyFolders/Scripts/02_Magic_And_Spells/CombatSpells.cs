using UnityEngine;

[RequireComponent(typeof(MageStats))]
[RequireComponent(typeof(SpellBook))]
public class CombatSpells : MonoBehaviour {
    [Header("Ustawienia Kuli Ognia")]
    public Transform cameraTransform;
    public float fireballSpeed = 28f;
    public float fireballBaseDamage = 35f;
    public float fireballLifetime = 4f;

    [Header("Ustawienia Lodowej Tarczy")]
    public float iceShieldDuration = 10f;
    public float iceShieldAbsorption = 60f;

    private MageStats stats;
    private SpellBook spellBook;
    private GameObject activeShieldVisual;
    private float activeShieldTimer = 0f;
    private float currentShieldAbsorption = 0f;
    public float CurrentShieldAbsorption => currentShieldAbsorption;

    public float GetScaledFireballDamage(int level)
    {
        return fireballBaseDamage + (level - 1) * 2.5f;
    }

    public float GetScaledShieldDuration(int level)
    {
        return iceShieldDuration + (level - 1) * 0.15f;
    }

    public float GetScaledShieldAbsorption(int level)
    {
        return iceShieldAbsorption + (level - 1) * 4f;
    }

    public bool IsIceShieldActive => activeShieldTimer > 0f;

    void Start()
    {
        stats = GetComponent(typeof(MageStats)) as MageStats;
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (activeShieldTimer > 0f)
        {
            activeShieldTimer -= Time.deltaTime;
            if (activeShieldVisual != null)
            {
                activeShieldVisual.transform.Rotate(Vector3.up * 35f * Time.deltaTime);
            }

            if (activeShieldTimer <= 0f)
            {
                activeShieldTimer = 0f;
                if (activeShieldVisual != null)
                {
                    Destroy(activeShieldVisual);
                }
                Debug.Log("[LODOWA TARCZA] Oslona rozpuscila sie.");
            }
        }
    }

    public bool CastFireball()
    {

        float cost = 18f;
        int spellLevel = 1;
        SpellData data = null;

        if (spellBook != null)
        {
            data = spellBook.GetSpellByName("Kula Ognia");
            if (data != null)
            {
                if (data.IsOnCooldown)
                {
                    Debug.Log($"[COOLDOWN] 'Kula Ognia' odnawia sie jeszcze przez {data.currentCooldown:F1}s.");
                    return false;
                }
                cost = data.GetEffectiveFocusCost();
                spellLevel = data.currentLevel;
            }
        }

        if (!stats.TrySpendFocus(cost)) return false;

        Transform aimTransform = cameraTransform != null ? cameraTransform : transform;
        Vector3 spawnPos = aimTransform.position + aimTransform.forward * 1.1f - Vector3.up * 0.15f;

        GameObject fireballObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fireballObj.name = "Fireball_Projectile";
        fireballObj.transform.position = spawnPos;
        fireballObj.transform.localScale = Vector3.one * 0.38f;

        SphereCollider col = fireballObj.GetComponent(typeof(SphereCollider)) as SphereCollider;
        if (col != null) col.isTrigger = true;

        Rigidbody rb = fireballObj.AddComponent(typeof(Rigidbody)) as Rigidbody;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = aimTransform.forward * fireballSpeed;

        Renderer rend = fireballObj.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(1f, 0.35f, 0.08f, 1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.05f) * 3.5f);
            rend.material = mat;
        }

        Light glow = fireballObj.AddComponent(typeof(Light)) as Light;
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.45f, 0.1f);
        glow.range = 6f;
        glow.intensity = 3f;

        FireballProjectile proj = fireballObj.AddComponent(typeof(FireballProjectile)) as FireballProjectile;
        proj.owner = gameObject;
        float finalDamage = GetScaledFireballDamage(spellLevel);
        proj.damage = finalDamage;
        Destroy(fireballObj, fireballLifetime);

        if (spellBook != null && data != null)
        {
            data.TriggerCooldown();
            spellBook.AdvanceSpellProgress(data);
        }

        Debug.Log($"[Kula Ognia Poz. {spellLevel} | Tier {data.CurrentTierRoman}] Wystrzelono pocisk (Obrazenia: {fireballBaseDamage:F0}, Koszt: {cost:F1}).");
        return true;
    }

    public bool CastIceShield()
    {
        float cost = 22f;
        int spellLevel = 1;
        SpellData data = null;

        if (spellBook != null)
        {
            data = spellBook.GetSpellByName("Lodowa Tarcza");
            if (data != null)
            {
                if (data.IsOnCooldown)
                {
                    Debug.Log($"[COOLDOWN] 'Lodowa Tarcza' odnawia sie jeszcze przez {data.currentCooldown:F1}s.");
                    return false;
                }
                cost = data.GetEffectiveFocusCost();
                spellLevel = data.currentLevel;
            }
        }

        if (!stats.TrySpendFocus(cost)) return false;

        if (activeShieldVisual != null)
        {
            Destroy(activeShieldVisual);
        }

        float finalDuration = GetScaledShieldDuration(spellLevel);
        currentShieldAbsorption = GetScaledShieldAbsorption(spellLevel);
        activeShieldTimer = finalDuration;
        activeShieldVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        activeShieldVisual.name = "IceShield_Aura";
        activeShieldVisual.transform.SetParent(transform, false);
        activeShieldVisual.transform.localPosition = Vector3.zero;
        activeShieldVisual.transform.localScale = new Vector3(1.65f, 2.25f, 1.65f);

        Collider col = activeShieldVisual.GetComponent(typeof(Collider)) as Collider;
        if (col != null) Destroy(col);

        Renderer rend = activeShieldVisual.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.color = new Color(0.25f, 0.8f, 1f, 0.24f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.15f, 0.65f, 1f) * 1.4f);
            rend.material = mat;
        }

        if (spellBook != null && data != null)
        {
            data.TriggerCooldown();
            spellBook.AdvanceSpellProgress(data);
        }

        Debug.Log($"[Lodowa Tarcza Poz. {spellLevel} | Tier {data.CurrentTierRoman}] Aktywowano oslone na {iceShieldDuration:F0}s (Koszt: {cost:F1}).");
        return true;
    }
}

public class FireballProjectile : MonoBehaviour {
    public GameObject owner;
    public float damage = 35f;
    private bool hasExploded = false;

    void OnTriggerEnter(Collider other)
    {
        if (hasExploded) return;
        if (owner != null && (other.gameObject == owner || other.transform.IsChildOf(owner.transform)))
            return;

        hasExploded = true;
        SpawnExplosionEffect(transform.position);
        Debug.Log($"[TRAFIENIE] Kula Ognia uderzyla w '{other.gameObject.name}' zadajac {damage:F0} obrazen!");
        TrainingTarget target = other.GetComponentInParent(typeof(TrainingTarget)) as TrainingTarget;
        if (target != null)
        {
            target.TakeThermalDamage(damage);
        }
        Destroy(gameObject);
    }

    void SpawnExplosionEffect(Vector3 pos)
    {
        GameObject blast = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        blast.name = "Fireball_Explosion";
        blast.transform.position = pos;
        blast.transform.localScale = Vector3.one * 1.6f;

        Collider col = blast.GetComponent(typeof(Collider)) as Collider;
        if (col != null) Destroy(col);

        Renderer rend = blast.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(1f, 0.5f, 0.1f, 0.85f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(1f, 0.45f, 0.05f) * 5f);
            rend.material = mat;
        }

        Light flash = blast.AddComponent(typeof(Light)) as Light;
        flash.type = LightType.Point;
        flash.color = new Color(1f, 0.45f, 0.1f);
        flash.range = 8f;
        flash.intensity = 6f;

        Destroy(blast, 0.22f);
    }
}