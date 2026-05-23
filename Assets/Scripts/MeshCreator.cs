using UnityEngine;

public class MeshCreator : MonoBehaviour
{
    public void CreateMesh(Vector3[] verts, int[] tris)
    {
        Mesh mesh = new Mesh
        {
            vertices = verts,
            triangles = tris
        };
        GameObject gameObject = new("Mesh", typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody));
        gameObject.GetComponent<MeshFilter>().mesh = mesh;
    }
}
