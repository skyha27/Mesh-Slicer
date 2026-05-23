using UnityEngine;

public class Sliceable : MonoBehaviour
{
    Mesh mesh;
    Vector3[] verticies = { new(0, 1, 0), new(1, 0, 0), new(0, 0, 0) };
    int[] triangles = new int[] { 0, 1, 2 };

    void Start()
    {
        mesh = new Mesh
        {
            vertices = verticies,
            triangles = triangles
        };
        //mesh.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void Update()
    {
        
    }
}
