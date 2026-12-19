using UnityEngine;

public class UniversityCampusBuilder : MonoBehaviour {
    [Header("Wymiary Okr¹g³ego Kampusu (100x100m -> Promieñ 50m)")]
    public float campusRadius = 50f;
    public int wallSegments = 64;
    public float outerWallHeight = 10f;
    public float outerWallThickness = 1.0f;
    public float gateWidth = 12f;
    public float gateHeight = 7f;

    [Header("Wyznaczone Parcele Budynków")]
    public Transform dormitoryPlot;
    public Transform gardensPlot;
    public Transform libraryPlot;
    public Transform mainUniversityPlot;
    public Transform universityTowerPlot;
    public Transform trainingFieldPlot;

    private GameObject campusRoot;
    private Material groundMat;
    private Material stoneMat;
    private Material darkStoneMat;
    private Material plotMat;
    private Material gardenMat;

    private void Start()
    {
        BuildCircularCampus();
    }

    [ContextMenu("Zbuduj Okr¹g³y Kampus (100x100m)")]
    public void BuildCircularCampus()
    {
        // Usuñ wszystkie stare wygenerowane wersje kampusu ze sceny
        GameObject oldCampus = GameObject.Find("University_CircularCampus_Exact");
        if (oldCampus != null) DestroyImmediate(oldCampus);

        if (campusRoot != null)
        {
            DestroyImmediate(campusRoot);
        }

        campusRoot = new GameObject("University_CircularCampus_Exact");

        PrepareMaterials();
        BuildCircularGroundAndWall();
        BuildAllPlotsExact();
    }

    private void PrepareMaterials()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        groundMat = new Material(urpLit);
        groundMat.color = new Color(0.24f, 0.27f, 0.23f);

        stoneMat = new Material(urpLit);
        stoneMat.color = new Color(0.36f, 0.35f, 0.38f);

        darkStoneMat = new Material(urpLit);
        darkStoneMat.color = new Color(0.22f, 0.22f, 0.25f);

        plotMat = new Material(urpLit);
        plotMat.color = new Color(0.30f, 0.29f, 0.32f);

        gardenMat = new Material(urpLit);
        gardenMat.color = new Color(0.18f, 0.34f, 0.19f);
    }

    private void BuildCircularGroundAndWall()
    {
        // 1. Wizualna p³yta terenu (BEZ collidera, ¿eby cylinder nie tworzy³ kopu³y!)
        GameObject visualGround = CreatePrimitive(PrimitiveType.Cylinder, "CampusGround_Visual", new Vector3(0f, -0.24f, 0f), new Vector3(campusRadius * 2f, 0.25f, campusRadius * 2f), 0f, groundMat);
        RemoveAllColliders(visualGround);

        // 2. Fizyczna, idealnie p³aska pod³oga kampusu (BoxCollider na Y = 0)
        GameObject physicsFloor = new GameObject("CampusGround_PhysicsFloor");
        physicsFloor.transform.SetParent(campusRoot.transform, false);
        physicsFloor.transform.localPosition = new Vector3(0f, -0.5f, 0f);
        BoxCollider box = physicsFloor.AddComponent(typeof(BoxCollider)) as BoxCollider;
        if (box != null)
        {
            box.size = new Vector3(campusRadius * 2.4f, 1.0f, campusRadius * 2.4f);
        }

        float angleStep = 360f / wallSegments;
        float segmentWidth = (2f * Mathf.PI * campusRadius) / wallSegments + 0.2f;
        float gateHalfAngle = (gateWidth * 0.5f / campusRadius) * Mathf.Rad2Deg;

        for (int i = 0; i < wallSegments; i++)
        {
            float angleDeg = i * angleStep;
            float deltaFromSouth = Mathf.Abs(Mathf.DeltaAngle(angleDeg, 180f));

            if (deltaFromSouth < gateHalfAngle) continue;

            float angleRad = angleDeg * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Sin(angleRad) * campusRadius, outerWallHeight * 0.5f, Mathf.Cos(angleRad) * campusRadius);
            CreatePrimitive(PrimitiveType.Cube, "OuterWall_" + i, pos, new Vector3(segmentWidth, outerWallHeight, outerWallThickness), angleDeg, stoneMat);
        }

        // Brama Wjazdowa na po³udniu
        Vector3 gateCenter = new Vector3(0f, 0f, -campusRadius);
        float lintelH = outerWallHeight - gateHeight;
        CreatePrimitive(PrimitiveType.Cube, "MainGate_Lintel", gateCenter + new Vector3(0f, gateHeight + lintelH * 0.5f, 0f), new Vector3(gateWidth + 1.5f, lintelH, outerWallThickness + 0.6f), 0f, darkStoneMat);
        CreatePrimitive(PrimitiveType.Cube, "GateBastion_L", gateCenter + new Vector3(-gateWidth * 0.5f - 1.0f, (outerWallHeight + 2f) * 0.5f, 0f), new Vector3(2.0f, outerWallHeight + 2f, 3.5f), 0f, darkStoneMat);
        CreatePrimitive(PrimitiveType.Cube, "GateBastion_R", gateCenter + new Vector3(gateWidth * 0.5f + 1.0f, (outerWallHeight + 2f) * 0.5f, 0f), new Vector3(2.0f, outerWallHeight + 2f, 3.5f), 0f, darkStoneMat);
    }

    private void BuildAllPlotsExact()
    {
        // 1. Dormitorium: 22x13m (Z = -31)
        dormitoryPlot = CreatePlotCube("Plot_Dormitory", new Vector3(-20f, 0f, -31f), new Vector3(22f, 0.12f, 13f), 22f, plotMat);

        // 2. Biblioteka: czêœæ 1 (20x31m) + czêœæ 2 (10x16m)
        libraryPlot = CreatePlotCube("Plot_Library_Part1", new Vector3(-34f, 0f, -2f), new Vector3(20f, 0.12f, 31f), 0f, plotMat);
        CreatePlotCube("Plot_Library_Part2", new Vector3(-29f, 0f, 21.5f), new Vector3(10f, 0.12f, 16f), 0f, plotMat);

        // 3. Pole treningowe: 33x19m
        trainingFieldPlot = CreatePlotCube("Plot_TrainingField", new Vector3(-2f, 0f, 35.5f), new Vector3(33f, 0.10f, 19f), 0f, darkStoneMat);

        // 4. Uniwersytet: czêœæ 1 (33x33m) + czêœæ 2 (24x24m) + Wie¿a (œrednica 14m, bez CapsuleCollidera)
        mainUniversityPlot = CreatePlotCube("Plot_University_Main", new Vector3(-3.5f, 0f, 4.5f), new Vector3(33f, 0.12f, 33f), 0f, plotMat);
        CreatePlotCube("Plot_University_EastWing", new Vector3(25f, 0f, 6f), new Vector3(24f, 0.12f, 24f), 0f, plotMat);
        universityTowerPlot = CreatePlotCylinder("Plot_University_Tower", new Vector3(-5f, 0f, 3f), 7f, 0.20f, darkStoneMat);

        // 5. Ogrody: 3 po³¹czone segmenty
        GameObject gardensGroup = new GameObject("Plot_Gardens_Group");
        gardensGroup.transform.SetParent(campusRoot.transform, false);
        gardensGroup.transform.localPosition = new Vector3(18f, 0f, -27f);
        gardensGroup.transform.localRotation = Quaternion.Euler(0f, -30f, 0f);

        gardensPlot = CreateChildCube(gardensGroup.transform, "Plot_Gardens_Part1_28x16", new Vector3(0f, 0.06f, -1f), new Vector3(28f, 0.12f, 16f), gardenMat);
        CreateChildCube(gardensGroup.transform, "Plot_Gardens_Part2_10x12", new Vector3(19f, 0.06f, 1f), new Vector3(10f, 0.12f, 12f), gardenMat);
        CreateChildCube(gardensGroup.transform, "Plot_Gardens_Part3_6x6", new Vector3(27f, 0f, 2f), new Vector3(6f, 0.12f, 6f), gardenMat);
    }

    private void RemoveAllColliders(GameObject target)
    {
        Component[] cols = target.GetComponents(typeof(Collider));
        for (int i = 0; i < cols.Length; i++)
        {
            DestroyImmediate(cols[i]);
        }
    }

    private Transform CreatePlotCube(string plotName, Vector3 pos, Vector3 scale, float yRot, Material mat)
    {
        GameObject go = CreatePrimitive(PrimitiveType.Cube, plotName, pos + new Vector3(0f, scale.y * 0.5f, 0f), scale, yRot, mat);
        return go.transform;
    }

    private Transform CreatePlotCylinder(string plotName, Vector3 pos, float radius, float height, Material mat)
    {
        GameObject go = CreatePrimitive(PrimitiveType.Cylinder, plotName, pos + new Vector3(0f, height * 0.5f, 0f), new Vector3(radius * 2f, height * 0.5f, radius * 2f), 0f, mat);
        RemoveAllColliders(go);
        return go.transform;
    }

    private Transform CreateChildCube(Transform parent, string objName, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;

        Renderer rend = go.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null) rend.sharedMaterial = mat;

        return go.transform;
    }

    private GameObject CreatePrimitive(PrimitiveType type, string objName, Vector3 localPos, Vector3 scale, float yRot, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = objName;
        go.transform.SetParent(campusRoot.transform, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);

        Renderer rend = go.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null) rend.sharedMaterial = mat;

        return go;
    }
}