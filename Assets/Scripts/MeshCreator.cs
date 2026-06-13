using UnityEngine;

public class MeshCreator : MonoBehaviour
{
    public void CreateMesh(MeshData meshData, Material originalMaterial)
    {
        if (meshData.vertices.Count > 0)
        {
            Mesh mesh = new()
            {
                vertices = meshData.vertices.ToArray(),
                triangles = meshData.triangles.ToArray(),
                uv = meshData.uvs.ToArray(),
            };
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            mesh.RecalculateUVDistributionMetrics();

            // Create new mesh gameobject
            GameObject gameObject = new("Mesh", typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody), typeof(MeshCollider));
            MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
            meshFilter.mesh = mesh;

            MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
            meshRenderer.material = originalMaterial;
            //meshRenderer.material = new Material(Shader.Find("Standard"));

            Rigidbody rigidbody = gameObject.GetComponent<Rigidbody>();
            rigidbody.isKinematic = true;

            MeshCollider meshCollider = gameObject.GetComponent<MeshCollider>();
            meshCollider.sharedMesh = mesh;
            meshCollider.convex = true;
            meshCollider.isTrigger = true;
        }
    }
}
