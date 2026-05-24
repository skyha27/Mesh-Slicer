using UnityEngine;

public class MeshCreator : MonoBehaviour
{
    public void CreateMesh(MeshData meshData)
    {
        if (meshData.vertices.Count > 0)
        {
            Mesh mesh = new()
            {
                vertices = meshData.vertices.ToArray(),
                triangles = meshData.triangles.ToArray(),
            };
            GameObject gameObject = new("Mesh", typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody), typeof(MeshCollider));
            gameObject.GetComponent<MeshFilter>().mesh = mesh;
            gameObject.GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
            gameObject.GetComponent<Rigidbody>().isKinematic = true;
            gameObject.GetComponent<MeshCollider>().convex = true;
            gameObject.GetComponent<MeshCollider>().isTrigger = true;
        }
    }
}
