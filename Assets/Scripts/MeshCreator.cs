using UnityEngine;

public class MeshCreator : MonoBehaviour
{
    public GameObject? CreateMesh(Sliceable sliceable, MeshData meshData, Material originalMaterial, Material? capMaterial = null)
    {
        if (meshData.vertices.Count == 0)
        {
            return null;
        }
        Mesh mesh = new()
        {
            vertices = meshData.vertices.ToArray(),
            triangles = meshData.triangles.ToArray(),
            uv = meshData.uvs.ToArray(),
        };

        mesh.subMeshCount = 2;
        mesh.SetTriangles(meshData.triangles, 0);
        mesh.SetTriangles(meshData.capTriangles, 1);

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateUVDistributionMetrics();

        // Create new mesh gameobject
        GameObject gameObject = new("Mesh", typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody), typeof(MeshCollider), typeof(MeshCollider), typeof(Sliceable));
        MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        meshFilter.mesh = mesh;

        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (capMaterial)
        {
            meshRenderer.materials = new Material[]
            {
                originalMaterial,
                capMaterial
            };
        }
        else
        {
            meshRenderer.materials = new Material[]
            {
                originalMaterial,
                originalMaterial
            };
        }

        Rigidbody rigidbody = gameObject.GetComponent<Rigidbody>();
        rigidbody.useGravity = true;

        Sliceable sliceabeScript = gameObject.GetComponent<Sliceable>();
        sliceabeScript.maintainMaterial = sliceable.maintainMaterial;
        sliceabeScript.XY = sliceable.XY;
        sliceabeScript.XZ = sliceable.XZ;
        sliceabeScript.YZ = sliceable.YZ;

        MeshCollider[] meshColliders = gameObject.GetComponents<MeshCollider>();
        meshColliders[0].sharedMesh = mesh;
        meshColliders[0].convex = true;
        meshColliders[0].isTrigger = true;

        meshColliders[1].sharedMesh = mesh;
        meshColliders[1].convex = true; 
        meshColliders[1].isTrigger = false;

        return gameObject;
    }
}
