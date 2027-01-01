using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class RoomWall : MonoBehaviour
{
    private GameObject player;
    private Material mat;
    private EventInstance barrierSound;

    // triangulos das paredes em coordenadas do mundo (3 vertices cada)
    private readonly List<Vector3> wallTris = new List<Vector3>();

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        mat = GetComponent<MeshRenderer>().material;
        CacheWalls();

        if (AudioManager.instance == null || player == null || wallTris.Count == 0) return;

        barrierSound = RuntimeManager.CreateInstance(AudioManager.instance.Events.BarrierLoop);
        UpdateSoundPosition();
        barrierSound.start();
    }

    void Update()
    {
        if (player == null) return;

        if (mat != null) mat.SetVector("_Pos", player.transform.position);
        UpdateSoundPosition();
    }

    // calculado uma vez so: as paredes nao se movem
    private void CacheWalls()
    {
        Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
        Vector3[] vertices = mesh.vertices;
        int[] indices = mesh.triangles;

        for (int i = 0; i < indices.Length; i += 3)
        {
            Vector3 a = transform.TransformPoint(vertices[indices[i]]);
            Vector3 b = transform.TransformPoint(vertices[indices[i + 1]]);
            Vector3 c = transform.TransformPoint(vertices[indices[i + 2]]);

            // ignora chao e teto, so interessam as faces em pe
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (Mathf.Abs(normal.y) > 0.7f) continue;

            wallTris.Add(a);
            wallTris.Add(b);
            wallTris.Add(c);
        }
    }

    // o som "anda" pela parede, sempre no ponto mais perto do player
    private void UpdateSoundPosition()
    {
        if (!barrierSound.isValid()) return;

        Vector3 target = player.transform.position + Vector3.up;
        Vector3 closest = target;
        float best = float.MaxValue;

        for (int i = 0; i < wallTris.Count; i += 3)
        {
            Vector3 point = ClosestOnTriangle(target, wallTris[i], wallTris[i + 1], wallTris[i + 2]);
            float sqr = (point - target).sqrMagnitude;

            if (sqr < best)
            {
                best = sqr;
                closest = point;
            }
        }

        closest.y = player.transform.position.y; // mede so a distancia horizontal
        barrierSound.set3DAttributes(RuntimeUtils.To3DAttributes(closest));
    }

    private static Vector3 ClosestOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return a;

        Vector3 bp = p - b;
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return b;

        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));

        Vector3 cp = p - c;
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return c;

        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));

        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f)
            return b + (c - b) * ((d4 - d3) / ((d4 - d3) + (d5 - d6)));

        float denom = 1f / (va + vb + vc);
        return a + ab * (vb * denom) + ac * (vc * denom);
    }

    void OnDestroy()
    {
        if (!barrierSound.isValid()) return;

        barrierSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        barrierSound.release();
    }
}