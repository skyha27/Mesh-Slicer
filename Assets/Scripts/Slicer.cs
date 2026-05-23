using UnityEngine;

public class Slicer : MonoBehaviour
{
    public 
    Mesh positiveMesh;
    Mesh negativeMesh;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SplitTriangles(Vector3[] verts, int[] tris, Collider collider)
    {
        // case all verticies are on same side
        collider.gameObject.GetComponent<Sliceable>().mesh = new Mesh
        {
            vertices = verts,
            triangles = tris
        };
        

        // case verts 1 and verts 2 are on same side
    }

    void OnTriggerEnter(Collider collider)
    {
        Debug.Log("Entered mesh");
        Mesh mesh = collider.gameObject.GetComponent<Sliceable>().mesh;
        int[] meshTriangles = mesh.triangles;
        Vector3[] meshVerticies = mesh.vertices;

        //SplitTriangles(meshVerticies, meshTriangles);
        //// get mesh triangle
        //for (int i = 0; i < meshTriangles.Length; i += 3)
        //{
        //    Vector3[] verts = new Vector3[]
        //    {
        //        meshVerticies[meshTriangles[i]],
        //        meshVerticies[meshTriangles[i+1]],
        //        meshVerticies[meshTriangles[i+2]],
        //    };
        //    Debug.Log($"Verts: {verts}");
        //    Triangle triangle = new (verts);
        //    SplitTriangles(triangle);
        //}
    }
}

public class Triangle
{
    Vector3[] verticies;
    public Triangle(Vector3[] newVerticies)
    {
        verticies = newVerticies;
    }
}
