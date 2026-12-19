using UnityEngine;

public class MagicPortal : MonoBehaviour {
    [Header("Konfiguracja Teleportacji")]
    public string portalLabel = "Portal";
    public Vector3 targetPosition;
    public float targetYaw = 0f;
    public bool requireInteractKey = false;

    [Header("Zabezpieczenie przed pêtl¹ teleportacji")]
    public float cooldownSeconds = 1.2f;

    private static float lastTeleportTime = -10f;
    private bool playerInside = false;
    private Transform cachedPlayer;

    private void Update()
    {
        if (!playerInside || cachedPlayer == null) return;

        if (requireInteractKey && Input.GetKeyDown(KeyCode.F))
        {
            ExecuteTeleport(cachedPlayer);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastTeleportTime < cooldownSeconds) return;

        MageController mage = other.GetComponent(typeof(MageController)) as MageController;
        if (mage == null) mage = other.GetComponentInParent(typeof(MageController)) as MageController;

        if (mage != null)
        {
            cachedPlayer = mage.transform;
            playerInside = true;

            if (!requireInteractKey)
            {
                ExecuteTeleport(cachedPlayer);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        MageController mage = other.GetComponent(typeof(MageController)) as MageController;
        if (mage == null) mage = other.GetComponentInParent(typeof(MageController)) as MageController;

        if (mage != null && mage.transform == cachedPlayer)
        {
            playerInside = false;
            cachedPlayer = null;
        }
    }

    public void ExecuteTeleport(Transform playerTransform)
    {
        lastTeleportTime = Time.time;

        CharacterController cc = playerTransform.GetComponent(typeof(CharacterController)) as CharacterController;
        if (cc != null) cc.enabled = false;

        playerTransform.position = targetPosition;
        playerTransform.rotation = Quaternion.Euler(0f, targetYaw, 0f);

        if (cc != null) cc.enabled = true;
    }

    private void OnGUI()
    {
        if (!playerInside || !requireInteractKey) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 18;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        float w = 320f;
        float h = 42f;
        GUI.Box(new Rect((Screen.width - w) * 0.5f, Screen.height * 0.72f, w, h), "[F] " + portalLabel, style);
    }
}