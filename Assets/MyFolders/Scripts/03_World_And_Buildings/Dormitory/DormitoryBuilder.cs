using UnityEngine;

public class DormitoryBuilder : MonoBehaviour {
    [Header("Twój Model 3D z Blendera (.fbx)")]
    public GameObject customDormitoryModel;
    public Vector3 modelRotationOffset = Vector3.zero;
    public float modelScale = 1.0f;

    [Header("Pozycja Budynku Dormitorium (wg Parceli)")]
    public Vector3 buildingCenter = new Vector3(-20f, 0f, -31f);
    public float buildingYaw = 22f;

    [Header("Pozycja Ukrytej Okr¹g³ej Sali (Przestrzeñ Kieszeniowa)")]
    public Vector3 pocketRoomCenter = new Vector3(-20f, -200f, -31f);
    public float roomRadius = 8.5f;
    public float roomHeight = 5.0f;

    private GameObject dormRoot;
    private Material floorMat;
    private Material wallMat;
    private Material darkStoneMat;
    private Material roofMat;
    private Material woodMat;
    private Material magicMat;

    private void Start()
    {
        BuildFullDormitory();
    }

    [ContextMenu("Zbuduj Budynek Dormitorium")]
    public void BuildFullDormitory()
    {
        GameObject oldDorm = GameObject.Find("Building_Dormitory_Complete");
        if (oldDorm != null) DestroyImmediate(oldDorm);

        if (dormRoot != null)
        {
            DestroyImmediate(dormRoot);
        }

        dormRoot = new GameObject("Building_Dormitory_Complete");

        PrepareMaterials();
        BuildExteriorCorridorBuilding();
        BuildPocketRoundRoom();
    }

    private void PrepareMaterials()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        floorMat = new Material(urpLit);
        floorMat.color = new Color(0.24f, 0.25f, 0.28f);

        wallMat = new Material(urpLit);
        wallMat.color = new Color(0.38f, 0.36f, 0.40f);

        darkStoneMat = new Material(urpLit);
        darkStoneMat.color = new Color(0.20f, 0.20f, 0.24f);

        roofMat = new Material(urpLit);
        roofMat.color = new Color(0.28f, 0.16f, 0.16f);

        woodMat = new Material(urpLit);
        woodMat.color = new Color(0.36f, 0.22f, 0.13f);

        magicMat = new Material(urpLit);
        magicMat.color = new Color(0.15f, 0.65f, 0.95f);
        magicMat.EnableKeyword("_EMISSION");
        magicMat.SetColor("_EmissionColor", new Color(0.1f, 0.5f, 0.9f) * 1.8f);
    }

    private void BuildExteriorCorridorBuilding()
    {
        GameObject ext = new GameObject("Dormitory_CorridorHall_22x13");
        ext.transform.SetParent(dormRoot.transform, false);
        ext.transform.localPosition = buildingCenter;
        ext.transform.localRotation = Quaternion.Euler(0f, buildingYaw, 0f);

        float length = 22f;
        float width = 13f;
        float height = 5.5f;

        if (customDormitoryModel != null)
        {
            GameObject modelInstance = Instantiate(customDormitoryModel, ext.transform);
            modelInstance.name = "Dormitory_CustomMesh";
            modelInstance.transform.localPosition = Vector3.zero;
            modelInstance.transform.localRotation = Quaternion.Euler(modelRotationOffset);
            modelInstance.transform.localScale = Vector3.one * modelScale;
            EnsureMeshColliders(modelInstance);
        }
        else
        {
            BuildFallbackPrimitives(ext.transform, length, width, height);
        }

        // Portal na samym koñcu 22-metrowego korytarza (-X)
        Vector3 roomSpawnWorld = pocketRoomCenter + new Vector3(0f, 1.1f, -roomRadius + 2.8f);
        CreatePortalFrame(ext.transform, "Corridor_EndPortal", new Vector3(-length * 0.5f + 0.85f, 0.3f, 0f), 90f, roomSpawnWorld, 0f);

        // Neutralny Elemental-Stra¿nik patroluj¹cy œrodek korytarza
        CreateChild(ext.transform, PrimitiveType.Capsule, "ElementalGuardian_Neutral", new Vector3(-1.5f, 1.4f, 0f), new Vector3(1.2f, 1.3f, 1.2f), magicMat);
    }

    private void EnsureMeshColliders(GameObject rootObj)
    {
        Component[] filters = rootObj.GetComponentsInChildren(typeof(MeshFilter), true);
        for (int i = 0; i < filters.Length; i++)
        {
            MeshFilter mf = filters[i] as MeshFilter;
            if (mf != null && mf.sharedMesh != null)
            {
                GameObject go = mf.gameObject;
                if (go.GetComponent(typeof(Collider)) == null)
                {
                    go.AddComponent(typeof(MeshCollider));
                }
            }
        }
    }

    private void BuildFallbackPrimitives(Transform parent, float length, float width, float height)
    {
        CreateChild(parent, PrimitiveType.Cube, "Floor", new Vector3(0f, 0.15f, 0f), new Vector3(length, 0.3f, width), floorMat);
        CreateChild(parent, PrimitiveType.Cube, "Ceiling", new Vector3(0f, height + 0.15f, 0f), new Vector3(length, 0.3f, width), darkStoneMat);
        CreateChild(parent, PrimitiveType.Cube, "Wall_North", new Vector3(0f, height * 0.5f, width * 0.5f - 0.3f), new Vector3(length, height, 0.6f), wallMat);
        CreateChild(parent, PrimitiveType.Cube, "Wall_South", new Vector3(0f, height * 0.5f, -width * 0.5f + 0.3f), new Vector3(length, height, 0.6f), wallMat);
        CreateChild(parent, PrimitiveType.Cube, "Wall_FarEnd_Portal", new Vector3(-length * 0.5f + 0.3f, height * 0.5f, 0f), new Vector3(0.6f, height, width), wallMat);

        float doorW = 4.0f;
        float sideZ = (width - doorW) * 0.5f;
        float offsetZ = doorW * 0.5f + sideZ * 0.5f;
        CreateChild(parent, PrimitiveType.Cube, "Wall_Entrance_L", new Vector3(length * 0.5f - 0.3f, height * 0.5f, -offsetZ), new Vector3(0.6f, height, sideZ), wallMat);
        CreateChild(parent, PrimitiveType.Cube, "Wall_Entrance_R", new Vector3(length * 0.5f - 0.3f, height * 0.5f, offsetZ), new Vector3(0.6f, height, sideZ), wallMat);
        CreateChild(parent, PrimitiveType.Cube, "Entrance_Lintel", new Vector3(length * 0.5f - 0.3f, height - 0.8f, 0f), new Vector3(0.7f, 1.6f, doorW), darkStoneMat);
    }

    private void BuildPocketRoundRoom()
    {
        GameObject room = new GameObject("Dormitory_RoundRoom_6Beds");
        room.transform.SetParent(dormRoot.transform, false);
        room.transform.localPosition = pocketRoomCenter;

        GameObject visFloor = CreateChild(room.transform, PrimitiveType.Cylinder, "Floor_Visual", new Vector3(0f, -0.25f, 0f), new Vector3(roomRadius * 2f, 0.25f, roomRadius * 2f), floorMat);
        RemoveColliders(visFloor);

        GameObject physFloor = new GameObject("Floor_Physics");
        physFloor.transform.SetParent(room.transform, false);
        physFloor.transform.localPosition = new Vector3(0f, -0.5f, 0f);
        BoxCollider box = physFloor.AddComponent(typeof(BoxCollider)) as BoxCollider;
        if (box != null) box.size = new Vector3(roomRadius * 2.2f, 1.0f, roomRadius * 2.2f);

        GameObject ceiling = CreateChild(room.transform, PrimitiveType.Cylinder, "Ceiling", new Vector3(0f, roomHeight + 0.25f, 0f), new Vector3(roomRadius * 2f, 0.25f, roomRadius * 2f), wallMat);
        RemoveColliders(ceiling);

        int segments = 24;
        float angleStep = 360f / segments;
        float segW = (2f * Mathf.PI * roomRadius) / segments + 0.15f;

        for (int i = 0; i < segments; i++)
        {
            float angleDeg = i * angleStep;
            float angleRad = angleDeg * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Sin(angleRad) * roomRadius, roomHeight * 0.5f, Mathf.Cos(angleRad) * roomRadius);
            Quaternion rot = Quaternion.Euler(0f, angleDeg, 0f);

            if (i == 0 || i == 1 || i == segments - 1)
            {
                CreateSegment(room.transform, "WindowBottom", pos, rot, new Vector3(segW, 1.1f, 0.5f), 0.55f, wallMat);
                CreateSegment(room.transform, "WindowTop", pos, rot, new Vector3(segW, 0.9f, 0.5f), roomHeight - 0.45f, wallMat);
                CreateSegment(room.transform, "WindowGlass", pos, rot, new Vector3(segW, roomHeight - 2.0f, 0.1f), 1.1f + (roomHeight - 2.0f) * 0.5f, magicMat);
            }
            else
            {
                CreateSegment(room.transform, "Wall_" + i, pos, rot, new Vector3(segW, roomHeight, 0.5f), roomHeight * 0.5f, wallMat);
            }
        }

        GameObject wellBase = CreateChild(room.transform, PrimitiveType.Cylinder, "SummoningWell_Ring", new Vector3(0f, 0.50f, 0f), new Vector3(2.4f, 0.50f, 2.4f), darkStoneMat);
        RemoveColliders(wellBase);
        wellBase.AddComponent(typeof(BoxCollider));
        wellBase.AddComponent(typeof(SummoningWell));
        wellBase.AddComponent(typeof(OptionCraftRefillWaterskin));
        wellBase.AddComponent(typeof(OptionCraftItem));
        wellBase.AddComponent(typeof(OptionSummonBook));
        wellBase.AddComponent(typeof(OptionSummonIngredient));
        wellBase.AddComponent(typeof(OptionSummonSchedule));

        GameObject wellWater = CreateChild(room.transform, PrimitiveType.Cylinder, "SummoningWell_Core", new Vector3(0f, 0.88f, 0f), new Vector3(1.9f, 0.14f, 1.9f), magicMat);
        RemoveColliders(wellWater);

        float[] zOffsets = new float[] { -3.2f, 0.0f, 3.2f };
        for (int i = 0; i < zOffsets.Length; i++)
        {
            CreateBedSet(room.transform, "Left_" + (i + 1), -6.0f, zOffsets[i], 90f);
            CreateBedSet(room.transform, "Right_" + (i + 1), 6.0f, zOffsets[i], -90f);
        }

        Quaternion extRot = Quaternion.Euler(0f, buildingYaw, 0f);
        Vector3 corridorReturnWorld = buildingCenter + (extRot * new Vector3(-7.0f, 1.3f, 0f));
        CreatePortalFrame(room.transform, "Room_PortalGate", new Vector3(0f, 0f, -roomRadius + 0.8f), 0f, corridorReturnWorld, buildingYaw + 90f);
    }

    private void CreateBedSet(Transform parent, string label, float xPos, float zPos, float yRot)
    {
        GameObject set = new GameObject("BedSet_" + label);
        set.transform.SetParent(parent, false);
        set.transform.localPosition = new Vector3(xPos, 0f, zPos);
        set.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
CreateChild(set.transform, PrimitiveType.Cube, "Frame", new Vector3(0f, 0.25f, 0f), new Vector3(1.2f, 0.3f, 2.3f), woodMat);
        CreateChild(set.transform, PrimitiveType.Cube, "Mattress", new Vector3(0f, 0.48f, 0f), new Vector3(1.1f, 0.18f, 2.2f), floorMat);
        CreateChild(set.transform, PrimitiveType.Cube, "Chest", new Vector3(0f, 0.3f, 1.65f), new Vector3(1.0f, 0.6f, 0.55f), woodMat);
    }
    private void CreatePortalFrame(Transform parent, string gateName, Vector3 localPos, float yRot, Vector3 destWorldPos, float destYaw)
    {
        GameObject gate = new GameObject(gateName);
        gate.transform.SetParent(parent, false);
        gate.transform.localPosition = localPos;
        gate.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
        CreateChild(gate.transform, PrimitiveType.Cube, "Frame_L", new Vector3(-1.1f, 1.5f, 0f), new Vector3(0.3f, 3.0f, 0.4f), darkStoneMat);
        CreateChild(gate.transform, PrimitiveType.Cube, "Frame_R", new Vector3(1.1f, 1.5f, 0f), new Vector3(0.3f, 3.0f, 0.4f), darkStoneMat);
        CreateChild(gate.transform, PrimitiveType.Cube, "Frame_Top", new Vector3(0f, 3.05f, 0f), new Vector3(2.5f, 0.3f, 0.4f), darkStoneMat);
        GameObject trigger = CreateChild(gate.transform, PrimitiveType.Cube, gateName + "_Trigger", new Vector3(0f, 1.45f, 0f), new Vector3(1.9f, 2.8f, 0.3f), magicMat);
        Collider col = trigger.GetComponent(typeof(Collider)) as Collider;
        if (col != null) col.isTrigger = true;
        MagicPortal portal = trigger.AddComponent(typeof(MagicPortal)) as MagicPortal;
        if (portal != null)
        {
            portal.targetPosition = destWorldPos;
            portal.targetYaw = destYaw;
            portal.requireInteractKey = false;
        }
    }
    private void RemoveColliders(GameObject target)
    {
        Component[] cols = target.GetComponents(typeof(Collider));
        for (int i = 0; i < cols.Length; i++)
        {
            DestroyImmediate(cols[i]);
        }
    }
    private GameObject CreateChild(Transform parent, PrimitiveType type, string objName, Vector3 localPos, Vector3 scale, Material mat)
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
    private void CreateSegment(Transform parent, string objName, Vector3 basePos, Quaternion rot, Vector3 scale, float yCenter, Material mat)
    {
        Vector3 pos = new Vector3(basePos.x, yCenter, basePos.z);
        GameObject go = CreateChild(parent, PrimitiveType.Cube, objName, pos, scale, mat);
        go.transform.localRotation = rot;
    }
}