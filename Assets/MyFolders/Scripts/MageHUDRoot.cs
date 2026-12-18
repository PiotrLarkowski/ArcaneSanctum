using UnityEngine;
using UnityEngine.UI;
using Color = UnityEngine.Color;

public class MageHUDRoot : MonoBehaviour {
    public Transform HudCanvasTransform { get; private set; }
    public Sprite FlatSprite { get; private set; }
    public Sprite RoundSprite { get; private set; }
    public Font UiFont { get; private set; }

    private MageController controller;
    private Image aimDot;

    void Awake()
    {
        controller = GetComponent(typeof(MageController)) as MageController;
        UiFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;
        BuildTextures();
        BuildCanvasAndAim();
    }

    void Update()
    {
        if (aimDot != null && controller != null)
        {
            aimDot.enabled = controller.IsFirstPerson;
        }
    }

    void BuildTextures()
    {
        Texture2D flat = new Texture2D(1, 1);
        flat.SetPixel(0, 0, Color.white);
        flat.Apply();
        FlatSprite = Sprite.Create(flat, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        int dim = 64;
        Texture2D round = new Texture2D(dim, dim);
        float mid = dim * 0.5f;
        float rad = mid - 2f;
        for (int y = 0; y < dim; y++)
        {
            for (int x = 0; x < dim; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(mid, mid));
                round.SetPixel(x, y, d <= rad ? new Color(1f, 1f, 1f, Mathf.Clamp01((rad - d) * 0.5f + 0.5f)) : Color.clear);
            }
        }
        round.Apply();
        RoundSprite = Sprite.Create(round, new Rect(0, 0, dim, dim), new Vector2(0.5f, 0.5f));
    }

    void BuildCanvasAndAim()
    {
        GameObject rootObj = new GameObject("ArcaneHUD_Canvas");
        Canvas c = rootObj.AddComponent(typeof(Canvas)) as Canvas;
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler s = rootObj.AddComponent(typeof(CanvasScaler)) as CanvasScaler;
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920f, 1080f);
        HudCanvasTransform = rootObj.transform;

        GameObject dot = new GameObject("AimDot");
        dot.transform.SetParent(HudCanvasTransform, false);
        RectTransform rt = dot.AddComponent(typeof(RectTransform)) as RectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(8f, 8f);
        aimDot = dot.AddComponent(typeof(Image)) as Image;
        aimDot.sprite = RoundSprite;
        aimDot.color = new Color(1f, 1f, 1f, 0.85f);
    }
}