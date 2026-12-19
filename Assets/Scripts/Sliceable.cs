using UnityEditor;
using UnityEngine;

public class Sliceable : MonoBehaviour
{
    public bool maintainMaterial = true;
    public Material XY;
    public Material XZ;
    public Material YZ;

    // Inspector UI
    [InitializeOnLoadMethod]
    static void SetSlicerIcon()
    {
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Images/sliceable_icon.png");
        MonoScript script = MonoScript.FromMonoBehaviour(FindObjectOfType<Sliceable>());
        EditorGUIUtility.SetIconForObject(script, icon);
    }
}
