using System.Collections;
using UnityEngine;
using Color = UnityEngine.Color;

[RequireComponent(typeof(AcademyExamCourse))]
public class ExamArenaGenerator : MonoBehaviour {
    [Header("Ustawienia Labiryntu (Dlugie Korytarze pod Blink)")]
    public int gridWidth = 7;
    public int gridDepth = 7;
    public float corridorWidth = 5.5f;
    public float segmentLength = 11f;
    public float wallHeight = 18f;
    public int extraOpenings = 5;

    private AcademyExamCourse examCourse;
    private MazeLayoutSolver solver = new MazeLayoutSolver();
    private ArrayList spawnedObjects = new ArrayList();
    private Material stoneMat, floorMat, goalMat;

    void Awake()
    {
        examCourse = GetComponent(typeof(AcademyExamCourse)) as AcademyExamCourse;
        stoneMat = MakeMat(new Color(0.24f, 0.26f, 0.3f, 1f), false);
        floorMat = MakeMat(new Color(0.18f, 0.2f, 0.23f, 1f), false);
        goalMat = MakeMat(new Color(0.25f, 0.95f, 0.65f, 1f), true);
    }

    void Start() => GenerateNewCourse();

    Material MakeMat(Color col, bool emissive)
    {
        Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = col;
        if (emissive)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", col * 2.8f);
        }
        return m;
    }

    public void GenerateNewCourse()
    {
        ClearPreviousCourse();
        solver.BuildLayout(gridWidth, gridDepth, extraOpenings);

        Vector3 fwd = Vector3.forward;
        Vector3 right = Vector3.right;
        Vector3 entryStart = new Vector3(0f, 0f, -3f);
        float entryLen = 9f;

        // 1. Przedsionek o dokladnie tej samej szerokosci co korytarze labiryntu (segmentLength)
        Vector3 entryMid = entryStart + fwd * (entryLen * 0.5f);
        CreateBlock("EntryFloor", entryMid, new Vector3(segmentLength, 1f, entryLen), floorMat);
        CreateBlock("EntryWall_L", entryMid - right * (segmentLength * 0.5f + 0.5f), new Vector3(1f, wallHeight, entryLen), stoneMat);
        CreateBlock("EntryWall_R", entryMid + right * (segmentLength * 0.5f + 0.5f), new Vector3(1f, wallHeight, entryLen), stoneMat);
        CreateBlock("EntryWall_Back", entryStart - fwd * 0.5f, new Vector3(segmentLength + 2f, wallHeight, 1f), stoneMat);

        if (examCourse.startSpawnPoint == null)
        {
            examCourse.startSpawnPoint = new GameObject("StartSpawnPoint").transform;
            examCourse.startSpawnPoint.SetParent(transform);
        }
        examCourse.startSpawnPoint.position = new Vector3(0f, 1.6f, 0f);

        // 2. Siatka labiryntu laczaca sie bezposrednio za pulpitem (od Z = 6)
        Vector3 mazeBase = entryStart + fwd * (entryLen + segmentLength * 0.5f) - right * (solver.StartCol * segmentLength);
        float totalW = solver.Cols * segmentLength;
        float totalD = solver.Rows * segmentLength;
        Vector3 floorCenter = mazeBase + right * (totalW * 0.5f - segmentLength * 0.5f) + fwd * (totalD * 0.5f - segmentLength * 0.5f);
        CreateBlock("MazeFloor", floorCenter, new Vector3(totalW, 1f, totalD), floorMat);

        for (int x = 0; x < solver.Cols; x++)
        {
            for (int z = 0; z < solver.Rows; z++)
            {
                if (solver.Grid[x, z] == 0)
                {
                    Vector3 pos = mazeBase + right * (x * segmentLength) + fwd * (z * segmentLength) + Vector3.up * (wallHeight * 0.5f);
                    CreateBlock($"Wall_{x}_{z}", pos, new Vector3(segmentLength, wallHeight, segmentLength), stoneMat);
                }
            }
        }

        // 3. Kamien Mety w najdalszym zakatku labiryntu
        Vector3 goalPos = mazeBase + right * (solver.GoalCol * segmentLength) + fwd * (solver.GoalRow * segmentLength) + Vector3.up * 1.6f;
        GameObject stoneGoal = CreateBlock("GoalStone", goalPos, new Vector3(1.6f, 2.6f, 1.6f), goalMat);
        if (examCourse.finishZonePoint == null)
        {
            examCourse.finishZonePoint = new GameObject("FinishZonePoint").transform;
            examCourse.finishZonePoint.SetParent(transform);
        }
        examCourse.finishZonePoint.position = stoneGoal.transform.position;
    }

    GameObject CreateBlock(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = name;
        b.transform.position = pos;
        b.transform.rotation = transform.rotation;
        b.transform.localScale = scale;
        Renderer r = b.GetComponent(typeof(Renderer)) as Renderer;
        if (r != null && mat != null) r.material = mat;
        spawnedObjects.Add(b);
        return b;
    }

    void ClearPreviousCourse()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            GameObject o = spawnedObjects[i] as GameObject;
            if (o != null) Destroy(o);
        }
        spawnedObjects.Clear();
    }
}