using UnityEngine;

public class UniversityMainBuildingBuilder : MonoBehaviour {
    [Header("Parcele G³ównego Gmachu Uniwersytetu")]
    public Vector3 mainHallCenter = new Vector3(-3.5f, 0f, 4.5f);
    public Vector3 eastWingCenter = new Vector3(25.0f, 0f, 6.0f);
    public Vector3 centralTowerCenter = new Vector3(11.0f, 0f, 5.2f);

    [Header("Pozycje Podziemnych Sal Wyk³adowych")]
    public Vector3 lectureHall1Pos = new Vector3(-30f, -200f, 50f);
    public Vector3 lectureHall2Pos = new Vector3(0f, -200f, 50f);
    public Vector3 lectureHall3Pos = new Vector3(30f, -200f, 50f);

    private GameObject uniRoot;
    private Material wallMat;
    private Material darkStoneMat;
    private Material roofMat;
    private Material floorMat;
    private Material doorMat;

    private void Start()
    {
        BuildUniversityCampus();
    }

    [ContextMenu("Zbuduj G³ówny Gmach Uniwersytetu")]
    public void BuildUniversityCampus()
    {
        GameObject oldUni = GameObject.Find("Building_University_Main");
        if (oldUni != null) DestroyImmediate(oldUni);

        if (uniRoot != null) DestroyImmediate(uniRoot);
        uniRoot = new GameObject("Building_University_Main");

        PrepareMaterials();
        BuildMainHallBlock();
        BuildEastWingBlock();
        BuildCentralTower();
    }

    private void PrepareMaterials()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        wallMat = new Material(urpLit);
        wallMat.color = new Color(0.42f, 0.40f, 0.44f);

        darkStoneMat = new Material(urpLit);
        darkStoneMat.color = new Color(0.22f, 0.22f, 0.26f);

        roofMat = new Material(urpLit);
        roofMat.color = new Color(0.18f, 0.22f, 0.32f);

        floorMat = new Material(urpLit);
        floorMat.color = new Color(0.26f, 0.26f, 0.29f);

        doorMat = new Material(urpLit);
        doorMat.color = new Color(0.32f, 0.19f, 0.11f);
    }

    private void BuildMainHallBlock()
    {
        GameObject hall = new GameObject("Uni_MainHall_33x33");
        hall.transform.SetParent(uniRoot.transform, false);
        hall.transform.localPosition = mainHallCenter;

        float size = 33f;
        float height = 8.0f;
        float floorTopY = 0.15f;

        // Niska pod³oga (góra na 0.15m -> swobodne wejœcie dla CharacterControllera)
        CreateBox(hall.transform, "Floor", new Vector3(0f, floorTopY * 0.5f, 0f), new Vector3(size, floorTopY, size), floorMat);
        CreateBox(hall.transform, "Ceiling", new Vector3(0f, height + 0.2f, 0f), new Vector3(size + 0.6f, 0.5f, size + 0.6f), roofMat);
        CreateBox(hall.transform, "Wall_North", new Vector3(0f, height * 0.5f, size * 0.5f - 0.4f), new Vector3(size, height, 0.8f), wallMat);
        CreateBox(hall.transform, "Wall_West", new Vector3(-size * 0.5f + 0.4f, height * 0.5f, 0f), new Vector3(0.8f, height, size), wallMat);

        // Œciana wschodnia z przejœciem 5m do skrzyd³a wschodniego (24x24)
        BuildWallWithDoorwayX(hall.transform, "Wall_East", size * 0.5f - 0.4f, size, height, 5.0f, 4.5f);

        // Œciana frontowa (Po³udnie) z g³ównym wejœciem 5m
        BuildWallWithDoorwayZ(hall.transform, "Wall_South", -size * 0.5f + 0.4f, size, height, 5.0f, 5.0f);

        // £agodny próg wejœciowy przed drzwiami
        GameObject ramp = CreateBox(hall.transform, "Entrance_StepRamp", new Vector3(0f, 0.04f, -size * 0.5f - 0.4f), new Vector3(5.2f, 0.08f, 1.2f), darkStoneMat);
        ramp.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);

        // Drzwi pod [F] do Sal Wyk³adowych nr 1 i 2
        CreateInteractDoor(hall.transform, "Door_LectureHall_1", new Vector3(-9.0f, floorTopY, 15.6f), 0f, lectureHall1Pos + new Vector3(0f, 1.1f, -8.5f), 0f);
        CreateInteractDoor(hall.transform, "Door_LectureHall_2", new Vector3(9.0f, floorTopY, 15.6f), 0f, lectureHall2Pos + new Vector3(0f, 1.1f, -8.5f), 0f);
    }

    private void BuildEastWingBlock()
    {
        GameObject wing = new GameObject("Uni_EastWing_24x24");
        wing.transform.SetParent(uniRoot.transform, false);
        wing.transform.localPosition = eastWingCenter;

        float size = 24f;
        float height = 7.0f;
        float floorTopY = 0.15f;

        CreateBox(wing.transform, "Floor", new Vector3(0f, floorTopY * 0.5f, 0f), new Vector3(size, floorTopY, size), floorMat);
        CreateBox(wing.transform, "Ceiling", new Vector3(0f, height + 0.2f, 0f), new Vector3(size + 0.5f, 0.45f, size + 0.5f), roofMat);
        CreateBox(wing.transform, "Wall_North", new Vector3(0f, height * 0.5f, size * 0.5f - 0.35f), new Vector3(size, height, 0.7f), wallMat);
        CreateBox(wing.transform, "Wall_South", new Vector3(0f, height * 0.5f, -size * 0.5f + 0.35f), new Vector3(size, height, 0.7f), wallMat);
        CreateBox(wing.transform, "Wall_East", new Vector3(size * 0.5f - 0.35f, height * 0.5f, 0f), new Vector3(0.7f, height, size), wallMat);

        // Otwarte przejœcie od strony g³ównego holu (-X)
        BuildWallWithDoorwayX(wing.transform, "Wall_West", -size * 0.5f + 0.35f, size, height, 5.0f, 4.5f);

        // Drzwi pod [F] do Sali Wyk³adowej nr 3 (Laboratorium)
        CreateInteractDoor(wing.transform, "Door_LectureHall_3", new Vector3(11.1f, floorTopY, 0f), 90f, lectureHall3Pos + new Vector3(0f, 1.1f, -8.5f), 0f);
    }

    private void BuildWallWithDoorwayZ(Transform parent, string prefix, float zPos, float totalW, float height, float doorW, float doorH)
    {
        float sideW = (totalW - doorW) * 0.5f;
        float offsetX = doorW * 0.5f + sideW * 0.5f;
        float lintelH = height - doorH;
        CreateBox(parent, prefix + "_L", new Vector3(-offsetX, height * 0.5f, zPos), new Vector3(sideW, height, 0.8f), wallMat);
        CreateBox(parent, prefix + "_R", new Vector3(offsetX, height * 0.5f, zPos), new Vector3(sideW, height, 0.8f), wallMat);
        CreateBox(parent, prefix + "_Top", new Vector3(0f, doorH + lintelH * 0.5f, zPos), new Vector3(doorW, lintelH, 0.8f), darkStoneMat);
    }

    private void BuildWallWithDoorwayX(Transform parent, string prefix, float xPos, float totalW, float height, float doorW, float doorH)
    {
        float sideW = (totalW - doorW) * 0.5f;
        float offsetZ = doorW * 0.5f + sideW * 0.5f;
        float lintelH = height - doorH;
        CreateBox(parent, prefix + "_L", new Vector3(xPos, height * 0.5f, -offsetZ), new Vector3(0.8f, height, sideW), wallMat);
        CreateBox(parent, prefix + "_R", new Vector3(xPos, height * 0.5f, offsetZ), new Vector3(0.8f, height, sideW), wallMat);
        CreateBox(parent, prefix + "_Top", new Vector3(xPos, doorH + lintelH * 0.5f, 0f), new Vector3(0.8f, lintelH, doorW), darkStoneMat);
    }

    private void BuildCentralTower()
    {
        float radius = 7.0f;
        float height = 18.0f;
        GameObject tower = CreatePrimitive(uniRoot.transform, PrimitiveType.Cylinder, "Uni_CentralTower_14m", centralTowerCenter + new Vector3(0f, height * 0.5f, 0f), new Vector3(radius * 2f, height * 0.5f, radius * 2f), darkStoneMat);
        Component col = tower.GetComponent(typeof(Collider));
        if (col != null) DestroyImmediate(col);
        tower.AddComponent(typeof(BoxCollider));
    }

    private void CreateInteractDoor(Transform parent, string doorName, Vector3 localPos, float yRot, Vector3 destWorld, float destYaw)
    {
        GameObject frame = new GameObject(doorName);
        frame.transform.SetParent(parent, false);
        frame.transform.localPosition = localPos;
        frame.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);

        CreateBox(frame.transform, "Frame_L", new Vector3(-1.1f, 1.6f, 0f), new Vector3(0.3f, 3.2f, 0.4f), darkStoneMat);
        CreateBox(frame.transform, "Frame_R", new Vector3(1.1f, 1.6f, 0f), new Vector3(0.3f, 3.2f, 0.4f), darkStoneMat);
        CreateBox(frame.transform, "Frame_Top", new Vector3(0f, 3.35f, 0f), new Vector3(2.5f, 0.3f, 0.4f), darkStoneMat);

        GameObject doorLeaf = CreateBox(frame.transform, doorName + "_Trigger", new Vector3(0f, 1.6f, 0f), new Vector3(1.9f, 3.0f, 0.25f), doorMat);
        Collider col = doorLeaf.GetComponent(typeof(Collider)) as Collider;
        if (col != null) col.isTrigger = true;

        MagicPortal portal = doorLeaf.AddComponent(typeof(MagicPortal)) as MagicPortal;
        if (portal != null)
        {
            portal.targetPosition = destWorld;
            portal.targetYaw = destYaw;
            portal.requireInteractKey = true;
        }
    }

    private GameObject CreateBox(Transform parent, string objName, Vector3 localPos, Vector3 scale, Material mat)
    {
        return CreatePrimitive(parent, PrimitiveType.Cube, objName, localPos, scale, mat);
    }

    private GameObject CreatePrimitive(Transform parent, PrimitiveType type, string objName, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = objName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        Renderer rend = go.GetComponent(typeof(Renderer)) as Renderer;
        if (rend != null) rend.sharedMaterial = mat;
        return go;
    }
}