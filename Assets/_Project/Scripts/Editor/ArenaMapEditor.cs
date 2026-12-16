using UnityEditor;
using UnityEngine;
using MyGame.Map;

namespace MyGame.Editor
{
    [CustomEditor(typeof(ArenaMap))]
    public class ArenaMapEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var map = (ArenaMap)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Generator", EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(map.config == null))
            {
                if (GUILayout.Button("Generate"))
                    ArenaMapGenerator.Generate(map);

                if (GUILayout.Button("Randomize Seed + Generate"))
                {
                    Undo.RecordObject(map.config, "Randomize Arena Seed");
                    map.config.seed = Random.Range(int.MinValue, int.MaxValue);
                    EditorUtility.SetDirty(map.config);
                    ArenaMapGenerator.Generate(map);
                }
            }

            if (GUILayout.Button("Clear"))
                ArenaMapGenerator.Clear(map);
        }
    }
}
