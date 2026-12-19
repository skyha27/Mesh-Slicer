using UnityEngine;

public class MeshCreator : MonoBehaviour
{
    public GameObject? CreateMesh(Sliceable sliceable, MeshData meshData, Material[] originalMaterials, Material? capMaterial = null)
    {
        if (meshData.vertices.Count == 0)
        {
            return null;
        }
        Mesh mesh = new()
        {
            vertices = meshData.vertices.ToArray(),
            uv = meshData.uvs.ToArray(),
        };

        int submeshCount = meshData.submeshTriangles.Count;
        // Add space for the cap submesh
        mesh.subMeshCount = submeshCount + 1;
        // Loop through all submeshes besides cap
        for (int i = 0; i < submeshCount; i++)
        {
            mesh.SetTriangles(meshData.submeshTriangles[i], i);
        }
        // Add cap submesh
        mesh.SetTriangles(meshData.capTriangles, submeshCount);

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateUVDistributionMetrics();

        // Create new mesh gameobject
        GameObject gameObject = new("Mesh", typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody), typeof(MeshCollider), typeof(MeshCollider), typeof(Sliceable));
        MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        meshFilter.mesh = mesh;

        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        Material[] materials = new Material[mesh.subMeshCount];

        // Restore original materials
        for (int i = 0; i < submeshCount; i++)
        {
            materials[i] = i < originalMaterials.Length ? originalMaterials[i] : originalMaterials[0];
        }

        // Assign cap material
        materials[submeshCount] = capMaterial != null ? capMaterial : originalMaterials[0];

        meshRenderer.sharedMaterials = materials;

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
