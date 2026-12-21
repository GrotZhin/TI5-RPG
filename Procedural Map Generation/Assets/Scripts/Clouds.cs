using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Clouds : MonoBehaviour
{
    [Min(1)] public float tamanho = 150f;
    [Min(0.1f)] public float espessura = 4f;
    [Range(2, 32)] public int camadas = 14;

    Mesh mesh;
    bool precisaGerar;

    void OnEnable() => Gerar();
    void OnValidate() => precisaGerar = true;

    void Update()
    {
        if (precisaGerar) Gerar();
    }

    void OnDisable()
    {
        if (Application.isPlaying) Destroy(mesh);
        else DestroyImmediate(mesh);
    }

    void Gerar()
    {
        precisaGerar = false;
        if (mesh == null) mesh = new Mesh { name = "Clouds", hideFlags = HideFlags.DontSave };
        mesh.Clear();

        var v = new Vector3[camadas * 4];
        var uv = new Vector2[camadas * 4];
        var cor = new Color[camadas * 4];
        var tri = new int[camadas * 6];
        float m = tamanho * 0.5f;

        for (int c = 0; c < camadas; c++)
        {
            float h = c / (camadas - 1f);
            float y = h * espessura;
            int i = c * 4;

            v[i] = new Vector3(-m, y, -m);
            v[i + 1] = new Vector3(-m, y, m);
            v[i + 2] = new Vector3(m, y, m);
            v[i + 3] = new Vector3(m, y, -m);

            uv[i] = new Vector2(0, 0);
            uv[i + 1] = new Vector2(0, 1);
            uv[i + 2] = new Vector2(1, 1);
            uv[i + 3] = new Vector2(1, 0);

            for (int k = 0; k < 4; k++) cor[i + k] = new Color(h, 0, 0, 1);

            int[] q = { i, i + 1, i + 2, i, i + 2, i + 3 };
            q.CopyTo(tri, c * 6);
        }

        mesh.vertices = v;
        mesh.uv = uv;
        mesh.colors = cor;
        mesh.triangles = tri;
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = GetComponent<MeshRenderer>();
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
    }
}
