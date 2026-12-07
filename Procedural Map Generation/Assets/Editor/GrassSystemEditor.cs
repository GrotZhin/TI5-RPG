using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(GrassSystem))]
public class GrassSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var g = (GrassSystem)target;

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("Folhas salvas: " + g.BakedBladeCount, MessageType.Info);

        if (GUILayout.Button("Gerar e salvar grama", GUILayout.Height(30)))
        {
            Undo.RecordObject(g, "Gerar grama");
            byte[] bytes = g.GenerateAndPack();
            SaveFile(g, bytes);
            MarkDirty(g);
        }

        if (GUILayout.Button("Limpar grama"))
        {
            Undo.RecordObject(g, "Limpar grama");
            string path = g.bakedData != null ? AssetDatabase.GetAssetPath(g.bakedData) : null;
            g.ClearBaked();
            if (!string.IsNullOrEmpty(path)) AssetDatabase.DeleteAsset(path);
            MarkDirty(g);
        }
    }

    static void SaveFile(GrassSystem g, byte[] bytes)
    {
        if (string.IsNullOrEmpty(g.bakedId))
            g.bakedId = System.Guid.NewGuid().ToString("N").Substring(0, 8);

        const string folder = "Assets/GrassData";
        Directory.CreateDirectory(folder);

        string path = folder + "/Grass_" + g.bakedId + ".bytes";
        File.WriteAllBytes(path, bytes);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        g.bakedData = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
    }

    static void MarkDirty(GrassSystem g)
    {
        EditorUtility.SetDirty(g);

        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null)
            EditorSceneManager.MarkSceneDirty(stage.scene);
        else if (!Application.isPlaying)
            EditorSceneManager.MarkSceneDirty(g.gameObject.scene);

        SceneView.RepaintAll();
    }
}
