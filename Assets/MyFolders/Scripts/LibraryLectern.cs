using UnityEngine;

public class LibraryLectern : MonoBehaviour {
    [Header("Ustawienia Pulpitu Bibliotecznego")]
    public string lecternTitle = "Pulpit Biblioteczny";
    public float interactionRange = 3.2f;
    public KeyCode interactKey = KeyCode.F;

    private Transform playerTransform;
    private SpellBook spellBook;
    private SpellBookUI spellBookUI;
    private TextMesh promptLabel;
    private float feedbackTimer = 0f;

    void Start()
    {
        MageController controller = Object.FindFirstObjectByType(typeof(MageController)) as MageController;
        if (controller != null)
        {
            playerTransform = controller.transform;
            spellBook = controller.GetComponent(typeof(SpellBook)) as SpellBook;
            spellBookUI = controller.GetComponent(typeof(SpellBookUI)) as SpellBookUI;
        }

        CreatePromptLabel();
    }

    void Update()
    {
        if (playerTransform == null) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        bool inRange = dist <= interactionRange;

        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
        }

        if (promptLabel != null)
        {
            promptLabel.gameObject.SetActive(inRange);
            if (inRange)
            {
                if (Camera.main != null)
                {
                    Vector3 dir = promptLabel.transform.position - Camera.main.transform.position;
                    promptLabel.transform.rotation = Quaternion.LookRotation(dir);
                }

                if (feedbackTimer <= 0f)
                {
                    promptLabel.color = new Color(1f, 0.92f, 0.6f, 1f);
                    promptLabel.text = $"{lecternTitle}\n[{interactKey}] Studiuj Arkana (Progi 30/60/90)";
                }
            }
        }

        if (inRange && Input.GetKeyDown(interactKey))
        {
            PerformStudy();
        }
    }

    void PerformStudy()
    {
        if (spellBook == null) return;

        spellBook.StudyInLibrary();
        if (spellBookUI != null && spellBookUI.IsOpen)
        {
            spellBookUI.RefreshSpellList();
        }

        feedbackTimer = 2.5f;
        if (promptLabel != null)
        {
            promptLabel.color = new Color(0.45f, 1f, 0.55f, 1f);
            promptLabel.text = "Zglebiono wiedze! Progi zaklec odblokowane.";
        }
    }

    void CreatePromptLabel()
    {
        GameObject labelObj = new GameObject("Lectern_PromptLabel");
        labelObj.transform.SetParent(transform, false);
        labelObj.transform.localPosition = new Vector3(0f, 1.45f, 0f);

        promptLabel = labelObj.AddComponent(typeof(TextMesh)) as TextMesh;
        promptLabel.alignment = TextAlignment.Center;
        promptLabel.anchor = TextAnchor.LowerCenter;
        promptLabel.characterSize = 0.065f;
        promptLabel.fontSize = 36;
        promptLabel.color = new Color(1f, 0.92f, 0.6f, 1f);
    }
}