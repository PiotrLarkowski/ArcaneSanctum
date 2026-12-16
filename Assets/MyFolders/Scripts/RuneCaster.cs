using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

[RequireComponent(typeof(MageController))]
[RequireComponent(typeof(SpellBook))]
[RequireComponent(typeof(MovementSpells))]
public class RuneCaster : MonoBehaviour {
    [Header("Ustawienia Rysowania Run (PPM)")]
    public float minPointDistance = 14f;
    public float minStrokeLength = 90f;
    public Color runeTrailColor = new Color(0.45f, 0.85f, 1f, 0.95f);

    private MageController mageController;
    private SpellBook spellBook;
    private MovementSpells movementSpells;

    private bool isDrawing = false;
    private ArrayList drawnPoints = new ArrayList();
    private ArrayList trailSegments = new ArrayList();

    private RectTransform canvasRect;
    private Transform trailContainer;
    private RectTransform runeCursorRect;
    private Image runeCursorImg;
    private Text recognizedRuneText;
    private float textHideTimer = 0f;

    private Sprite whiteSprite;
    private Sprite circleSprite;

    void Start()
    {
        mageController = GetComponent(typeof(MageController)) as MageController;
        spellBook = GetComponent(typeof(SpellBook)) as SpellBook;
        movementSpells = GetComponent(typeof(MovementSpells)) as MovementSpells;

        CreateSprites();
        BuildRuneCanvas();
    }

    void CreateSprites()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        int size = 32;
        Texture2D circleTex = new Texture2D(size, size);
        float center = size / 2f;
        float radius = size / 2f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist <= radius)
                {
                    float alpha = Mathf.Clamp01((radius - dist) * 0.5f + 0.5f);
                    circleTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
                else
                {
                    circleTex.SetPixel(x, y, Color.clear);
                }
            }
        }
        circleTex.Apply();
        circleSprite = Sprite.Create(circleTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void BuildRuneCanvas()
    {
        GameObject canvasObj = new GameObject("RuneCaster_Canvas");
        Canvas canvas = canvasObj.AddComponent(typeof(Canvas)) as Canvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 15;

        CanvasScaler scaler = canvasObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasRect = canvasObj.GetComponent(typeof(RectTransform)) as RectTransform;

        GameObject containerObj = new GameObject("TrailContainer");
        containerObj.transform.SetParent(canvasObj.transform, false);
        trailContainer = containerObj.transform;

        // Magiczny kursor rysowania run (widoczny tylko podczas trzymania PPM)
        GameObject cursorObj = new GameObject("RuneCursor");
        cursorObj.transform.SetParent(canvasObj.transform, false);
        runeCursorRect = cursorObj.AddComponent(typeof(RectTransform)) as RectTransform;
        runeCursorRect.sizeDelta = new Vector2(18, 18);
        runeCursorImg = cursorObj.AddComponent(typeof(Image)) as Image;
        runeCursorImg.sprite = circleSprite;
        runeCursorImg.color = new Color(1f, 0.92f, 0.55f, 1f);
        cursorObj.SetActive(false);

        // Napis potwierdzajacy rozpoznana rune
        GameObject textObj = new GameObject("RecognizedRuneText");
        textObj.transform.SetParent(canvasObj.transform, false);
        RectTransform textRect = textObj.AddComponent(typeof(RectTransform)) as RectTransform;
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = new Vector2(400, 40);
        textRect.anchoredPosition = new Vector2(0, 140);

        Font defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;
        recognizedRuneText = textObj.AddComponent(typeof(Text)) as Text;
        recognizedRuneText.font = defaultFont;
        recognizedRuneText.fontSize = 20;
        recognizedRuneText.fontStyle = FontStyle.Bold;
        recognizedRuneText.alignment = TextAnchor.MiddleCenter;
        recognizedRuneText.color = new Color(1f, 0.92f, 0.65f, 1f);
        recognizedRuneText.text = "";
    }

    void Update()
    {
        if (textHideTimer > 0f)
        {
            textHideTimer -= Time.unscaledDeltaTime;
            if (textHideTimer <= 0f && recognizedRuneText != null)
            {
                recognizedRuneText.text = "";
            }
        }

        // Rozpoczecie rysowania po wcisnieciu PPM (tylko podczas normalnej gry, nie w menu)
        if (Input.GetMouseButtonDown(1) && !isDrawing)
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                StartDrawingRune();
            }
        }

        if (isDrawing)
        {
            UpdateDrawingRune();

            if (Input.GetMouseButtonUp(1))
            {
                FinishDrawingRune();
            }
        }
    }

    void StartDrawingRune()
    {
        isDrawing = true;
        ClearTrail();

        if (mageController != null)
        {
            mageController.SetRuneDrawingMode(true);
        }

        // Ustawiamy kursor dokladnie na srodku ekranu
        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        runeCursorRect.gameObject.SetActive(true);
        runeCursorRect.position = screenCenter;

        AddRunePoint(screenCenter);
    }

    void UpdateDrawingRune()
    {
        Vector2 mousePos = Input.mousePosition;
        runeCursorRect.position = mousePos;

        if (drawnPoints.Count > 0)
        {
            Vector2 lastPoint = (Vector2)drawnPoints[drawnPoints.Count - 1];
            if (Vector2.Distance(lastPoint, mousePos) >= minPointDistance)
            {
                AddRunePoint(mousePos);
            }
        }
    }

    void AddRunePoint(Vector2 screenPoint)
    {
        if (drawnPoints.Count > 0)
        {
            Vector2 prevPoint = (Vector2)drawnPoints[drawnPoints.Count - 1];
            CreateTrailLine(prevPoint, screenPoint);
        }
        drawnPoints.Add(screenPoint);
    }

    void CreateTrailLine(Vector2 startScreenPos, Vector2 endScreenPos)
    {
        GameObject lineObj = new GameObject("TrailSegment");
        lineObj.transform.SetParent(trailContainer, false);

        RectTransform rect = lineObj.AddComponent(typeof(RectTransform)) as RectTransform;
        Image img = lineObj.AddComponent(typeof(Image)) as Image;
        img.sprite = whiteSprite;
        img.color = runeTrailColor;

        Vector2 dir = endScreenPos - startScreenPos;
        float distance = dir.magnitude;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        rect.position = (startScreenPos + endScreenPos) * 0.5f;
        rect.sizeDelta = new Vector2(distance + 4f, 6f);
        rect.rotation = Quaternion.Euler(0f, 0f, angle);

        trailSegments.Add(lineObj);
    }

    void FinishDrawingRune()
    {
        isDrawing = false;
        runeCursorRect.gameObject.SetActive(false);

        if (mageController != null)
        {
            mageController.SetRuneDrawingMode(false);
        }

        string recognizedSpell = RecognizeRuneShape();
        ClearTrail();

        if (!string.IsNullOrEmpty(recognizedSpell))
        {
            ShowRuneFeedback($"RUNA: {recognizedSpell.ToUpper()}");
            CastRecognizedRuneSpell(recognizedSpell);
        }
        else if (drawnPoints.Count > 2)
        {
            ShowRuneFeedback("NIEZNANA RUNA");
        }

        drawnPoints.Clear();
    }

    string RecognizeRuneShape()
    {
        if (drawnPoints.Count < 3) return null;

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;
        float totalLength = 0f;

        for (int i = 0; i < drawnPoints.Count; i++)
        {
            Vector2 p = (Vector2)drawnPoints[i];
            if (p.x < minX) minX = p.x;
            if (p.x > maxX) maxX = p.x;
            if (p.y < minY) minY = p.y;
            if (p.y > maxY) maxY = p.y;

            if (i > 0)
            {
                Vector2 prev = (Vector2)drawnPoints[i - 1];
                totalLength += Vector2.Distance(prev, p);
            }
        }

        if (totalLength < minStrokeLength) return null;

        float width = maxX - minX;
        float height = maxY - minY;
        Vector2 startPoint = (Vector2)drawnPoints[0];
        Vector2 endPoint = (Vector2)drawnPoints[drawnPoints.Count - 1];
        float startEndDistance = Vector2.Distance(startPoint, endPoint);
        float maxDimension = Mathf.Max(width, height);

        // 1. Rozpoznawanie OKREGU (Blink): poczatek i koniec blisko siebie, ksztalt zblizony do kola
        if (width > 60f && height > 60f)
        {
            float aspectRatio = width / height;
            bool isClosedLoop = startEndDistance <= maxDimension * 0.48f;
            bool isRoughlyRound = aspectRatio >= 0.55f && aspectRatio <= 1.8f;
            bool hasEnoughPerimeter = totalLength >= maxDimension * 2.1f;

            if (isClosedLoop && isRoughlyRound && hasEnoughPerimeter)
            {
                return "Blink";
            }
        }

        // 2. Rozpoznawanie POZIOMEJ KRESKI Z LEWEJ NA PRAWA (Platforma)
        float deltaX = endPoint.x - startPoint.x;
if (deltaX > 80f && width > height * 2.5f)
        {
            return "Platforma";
        }
        return null;
    }
    void CastRecognizedRuneSpell(string spellName)
    {
        if (spellName == "Blink" && movementSpells != null)
        {
            movementSpells.CastBlink();
        }
        else if (spellName == "Platforma" && movementSpells != null)
        {
            movementSpells.CastElevator();
        }
    }
    void ShowRuneFeedback(string message)
    {
        if (recognizedRuneText != null)
        {
            recognizedRuneText.text = message;
            textHideTimer = 1.4f;
        }
    }
    void ClearTrail()
    {
        for (int i = 0; i < trailSegments.Count; i++)
        {
            GameObject seg = trailSegments[i] as GameObject;
            if (seg != null) Destroy(seg);
        }
        trailSegments.Clear();
    }
}