using System.Collections;
using UnityEngine;

public class MazeLayoutSolver {
    public int[,] Grid { get; private set; }
    public int Cols { get; private set; }
    public int Rows { get; private set; }
    public int StartCol { get; private set; }
    public int GoalCol { get; private set; }
    public int GoalRow { get; private set; }

    public void BuildLayout(int width, int depth, int extraOpenings)
    {
        Cols = width * 2 + 1;
        Rows = depth * 2 + 1;
        Grid = new int[Cols, Rows];
        StartCol = (width / 2) * 2 + 1;

        Carve(StartCol, 1);
        Grid[StartCol, 0] = 1;

        for (int k = 0; k < extraOpenings; k++)
        {
            int rx = Random.Range(2, Cols - 2);
            int rz = Random.Range(2, Rows - 2);
            if ((rx % 2 == 0) != (rz % 2 == 0)) Grid[rx, rz] = 1;
        }

        FindFurthestGoal(StartCol, 1);
    }

    void Carve(int cx, int cz)
    {
        Grid[cx, cz] = 1;
        int[] dirs = new int[] { 0, 1, 2, 3 };
        for (int i = 0; i < 4; i++)
        {
            int r = Random.Range(i, 4);
            int tmp = dirs[i]; dirs[i] = dirs[r]; dirs[r] = tmp;
        }

        for (int i = 0; i < 4; i++)
        {
            int dx = (dirs[i] == 0) ? 2 : (dirs[i] == 1 ? -2 : 0);
            int dz = (dirs[i] == 2) ? 2 : (dirs[i] == 3 ? -2 : 0);
            int nx = cx + dx;
            int nz = cz + dz;

            if (nx > 0 && nx < Cols - 1 && nz > 0 && nz < Rows - 1 && Grid[nx, nz] == 0)
            {
                Grid[cx + dx / 2, cz + dz / 2] = 1;
                Carve(nx, nz);
            }
        }
    }

    void FindFurthestGoal(int sx, int sz)
    {
        int[,] dist = new int[Cols, Rows];
        for (int x = 0; x < Cols; x++)
            for (int z = 0; z < Rows; z++) dist[x, z] = -1;

        ArrayList queue = new ArrayList();
        dist[sx, sz] = 0;
        queue.Add(new int[] { sx, sz });

        GoalCol = sx;
        GoalRow = sz;
        int maxDist = 0;
        int head = 0;

        while (head < queue.Count)
        {
            int[] c = queue[head++] as int[];
            if (dist[c[0], c[1]] > maxDist)
            {
                maxDist = dist[c[0], c[1]];
                GoalCol = c[0];
                GoalRow = c[1];
            }

            int[] ox = new int[] { 1, -1, 0, 0 };
            int[] oz = new int[] { 0, 0, 1, -1 };
            for (int i = 0; i < 4; i++)
            {
                int nx = c[0] + ox[i];
                int nz = c[1] + oz[i];
                if (nx >= 0 && nx < Cols && nz >= 0 && nz < Rows && Grid[nx, nz] == 1 && dist[nx, nz] == -1)
                {
                    dist[nx, nz] = dist[c[0], c[1]] + 1;
                    queue.Add(new int[] { nx, nz });
                }
            }
        }
    }
}