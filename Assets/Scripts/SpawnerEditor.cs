using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Spawner))]
public class SpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Spawner sp = (Spawner)target;

        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Debug Controls", EditorStyles.boldLabel);

        if (Application.isPlaying)
        {
            if (GUILayout.Button("Start Spawn"))
            {
                sp.StartWave(); 
            }
        }
        else
        {
            EditorGUILayout.HelpBox("Entra en Play Mode para usar los botones.", MessageType.Info);
        }
    }
}

