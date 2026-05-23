using UnityEngine;

public class Sliceable : MonoBehaviour
{
    public Mesh mesh;
    public Vector3[] verticies = { new(0, 1, 0), new(1, 0, 0), new(0, 0, 0) };
    public int[] triangles = new int[] { 0, 1, 2 };

    void Start()
    {
        mesh = new Mesh
        {
            vertices = verticies,
            triangles = triangles
        };
        GetComponent<MeshFilter>().mesh = mesh;
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        meshCollider.sharedMesh = mesh;
        meshCollider.convex = true;
        meshCollider.isTrigger = true;
    }

    void Update()
    {
        
    }
}
