using UnityEngine;

public class MeshCreator : MonoBehaviour
{
    public void CreateMesh(MeshData meshData)
    {
        if (meshData.verticies.Count > 0)
        {
            Mesh mesh = new()
            {
                vertices = meshData.verticies.ToArray(),
                triangles = meshData.triangles.ToArray(),
            };
            GameObject gameObject = new("Mesh", typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody));
            gameObject.GetComponent<MeshFilter>().mesh = mesh;
            gameObject.GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
            gameObject.GetComponent<Rigidbody>().isKinematic = true;
        }
    }
}
