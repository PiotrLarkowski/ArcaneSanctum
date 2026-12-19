using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

public class AcademyExamCourse : MonoBehaviour {
    [Header("Ustawienia Egzaminu Akademii (Labirynt Blink)")]
    public float timeLimitSeconds = 105f;
    public float interactionRange = 3.2f;
    public KeyCode startExamKey = KeyCode.F;

    [Header("Punkty Toru (Generowane automatycznie)")]
    public Transform startSpawnPoint;
    public Transform finishZonePoint;
    public float fallResetY = -2f;

    private Transform playerTransform;
    private CharacterController playerCC;
    private MageStats mageStats;
    private ExamArenaGenerator arenaGenerator;

    private bool examActive = false;
    private bool canQuickRestartAnywhere = false;
    private float remainingTime = 0f;
    private Text timerBannerText;
    private TextMesh startPromptLabel;

    void Start()
    {
        MageController mc = Object.FindFirstObjectByType(typeof(MageController)) as MageController;
        if (mc != null)
        {
            playerTransform = mc.transform;
            playerCC = mc.GetComponent(typeof(CharacterController)) as CharacterController;
            mageStats = mc.GetComponent(typeof(MageStats)) as MageStats;
        }

        arenaGenerator = GetComponent(typeof(ExamArenaGenerator)) as ExamArenaGenerator;
        BuildLecternVisual();
        BuildTimerUI();
        CreateStartPrompt();
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distToStart = Vector3.Distance(transform.position, playerTransform.position);
        bool nearStart = !examActive && distToStart <= interactionRange;

        if (startPromptLabel != null)
        {
            startPromptLabel.gameObject.SetActive(nearStart);
            if (nearStart && Camera.main != null)
            {
                Vector3 dir = startPromptLabel.transform.position - Camera.main.transform.position;
                startPromptLabel.transform.rotation = Quaternion.LookRotation(dir);
            }
        }

        if ((nearStart || canQuickRestartAnywhere) && Input.GetKeyDown(startExamKey))
        {
            BeginExam();
        }

        if (!examActive) return;

        remainingTime -= Time.deltaTime;
        if (timerBannerText != null)
        {
            timerBannerText.color = remainingTime <= 15f ? new Color(1f, 0.3f, 0.25f, 1f) : new Color(1f, 0.92f, 0.6f, 1f);
            timerBannerText.text = $"EGZAMIN AKADEMII: LABIRYNT   |   POZOSTALY CZAS: {Mathf.Max(0f, remainingTime):F1}s";
        }

        if (playerTransform.position.y < fallResetY && startSpawnPoint != null)
        {
            TeleportPlayer(startSpawnPoint.position);
        }

        if (finishZonePoint != null && Vector3.Distance(playerTransform.position, finishZonePoint.position) <= 2.5f)
        {
            FinishExam(true);
            return;
        }

        if (remainingTime <= 0f)
        {
            FinishExam(false);
        }
    }

    public void BeginExam()
    {
        if (arenaGenerator != null)
        {
            arenaGenerator.GenerateNewCourse();
        }

        if (mageStats != null)
        {
            mageStats.currentFocus = mageStats.maxFocus;
        }

        if (startSpawnPoint != null)
        {
            TeleportPlayer(startSpawnPoint.position);
        }

        remainingTime = timeLimitSeconds;
        examActive = true;
        canQuickRestartAnywhere = false;
        if (timerBannerText != null) timerBannerText.gameObject.SetActive(true);
    }

    void FinishExam(bool passed)
    {
        examActive = false;
        canQuickRestartAnywhere = !passed;

        if (timerBannerText != null)
        {
            timerBannerText.color = passed ? new Color(0.4f, 1f, 0.55f, 1f) : new Color(1f, 0.35f, 0.3f, 1f);
            timerBannerText.text = passed
                ? $"EGZAMIN ZDANY! Czas zapasu: {remainingTime:F1}s"
                : $"EGZAMIN NIEZDANY! Wcisnij [{startExamKey}] w dowolnym miejscu, aby wrocic przed pulpit.";
        }
    }

    void TeleportPlayer(Vector3 targetPos)
    {
        if (playerCC != null) playerCC.enabled = false;
        playerTransform.position = targetPos;
        playerTransform.rotation = Quaternion.identity;
        if (playerCC != null) playerCC.enabled = true;
    }

    void BuildLecternVisual()
    {
        Material goldMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        goldMat.color = new Color(1f, 0.82f, 0.15f, 1f);
        goldMat.EnableKeyword("_EMISSION");
        goldMat.SetColor("_EmissionColor", new Color(1f, 0.78f, 0.1f) * 1.4f);

        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pillar.name = "Lectern_Pillar";
        pillar.transform.SetParent(transform, false);
        pillar.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        pillar.transform.localScale = new Vector3(0.75f, 1.2f, 0.65f);
        Renderer r1 = pillar.GetComponent(typeof(Renderer)) as Renderer;
        if (r1 != null) r1.material = goldMat;

        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "Lectern_Top";
        top.transform.SetParent(transform, false);
        top.transform.localPosition = new Vector3(0f, 1.25f, 0f);
        top.transform.localRotation = Quaternion.Euler(18f, 0f, 0f);
        top.transform.localScale = new Vector3(1.15f, 0.14f, 0.85f);
        Renderer r2 = top.GetComponent(typeof(Renderer)) as Renderer;
        if (r2 != null) r2.material = goldMat;
    }

    void CreateStartPrompt()
    {
        GameObject obj = new GameObject("ExamStart_Prompt");
        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = new Vector3(0f, 1.75f, 0f);
        startPromptLabel = obj.AddComponent(typeof(TextMesh)) as TextMesh;
        startPromptLabel.alignment = TextAlignment.Center;
        startPromptLabel.anchor = TextAnchor.LowerCenter;
        startPromptLabel.characterSize = 0.065f;
        startPromptLabel.fontSize = 34;
        startPromptLabel.color = new Color(1f, 0.92f, 0.6f, 1f);
        startPromptLabel.text = $"Egzamin Praktyczny: Labirynt\n[{startExamKey}] Rozpocznij Probe";
    }

    void BuildTimerUI()
    {
        GameObject canvasObj = new GameObject("ExamTimer_Canvas");
        Canvas c = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 15;
        CanvasScaler s = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920f, 1080f);

        GameObject txtObj = new GameObject("TimerText");
        txtObj.transform.SetParent(canvasObj.transform, false);
        RectTransform rt = txtObj.AddComponent(typeof(RectTransform)) as RectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(1000f, 44f);
        rt.anchoredPosition = new Vector2(0f, -58f);

        timerBannerText = txtObj.AddComponent(typeof(Text)) as Text;
        timerBannerText.font = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;
        timerBannerText.fontSize = 22;
        timerBannerText.fontStyle = FontStyle.Bold;
        timerBannerText.alignment = TextAnchor.MiddleCenter;
        timerBannerText.gameObject.SetActive(false);
    }
}