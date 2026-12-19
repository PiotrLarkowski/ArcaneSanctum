using UnityEngine;

public class RuntimeGroundPlane : MonoBehaviour {
    [Header("Parametry P³aszczyzny Terenu")]
    public Vector3 planePosition = Vector3.zero;
    public Vector3 planeScale = new Vector3(30f, 30f, 30f);
    public Color groundColor = new Color(0.18f, 0.20f, 0.18f);

    private GameObject groundPlane;

    private void Start()
    {
        BuildGroundPlane();
    }

    public void BuildGroundPlane()
    {
        if (groundPlane != null)
        {
            DestroyImmediate(groundPlane);
        }

        groundPlane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        groundPlane.name = "Runtime_Ground_Plane";
        groundPlane.transform.position = planePosition;
        groundPlane.transform.rotation = Quaternion.identity;
        groundPlane.transform.localScale = planeScale;

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        Material mat = new Material(urpLit);
        mat.color = groundColor;

        Renderer rend = groundPlane.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null) rend.sharedMaterial = mat;
    }
}