using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Sliceable))]
public class SliceableEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Sliceable sliceable = (Sliceable)target;

        serializedObject.Update();

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("maintainMaterial")
        );

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Cap Materials", EditorStyles.boldLabel);

        DrawMaterial("XY", sliceable.XY);
        DrawMaterial("XZ", sliceable.XZ);
        DrawMaterial("YZ", sliceable.YZ);

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawMaterial(string propertyName, Material material)
    {
        EditorGUILayout.BeginVertical();

        EditorGUILayout.LabelField(propertyName, EditorStyles.boldLabel);
        //EditorGUILayout.LabelField("temp", EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal();

        if (material != null)
        {
            Texture preview = AssetPreview.GetAssetPreview(material);

            if (preview == null)
                preview = AssetPreview.GetMiniThumbnail(material);

            GUILayout.Label(preview, GUILayout.Width(50), GUILayout.Height(50));
        }
        else
        {
            GUILayout.Box("None", GUILayout.Width(50), GUILayout.Height(50));
        }

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty(propertyName),
            GUIContent.none,
            GUILayout.Height(50)
        );

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }
}