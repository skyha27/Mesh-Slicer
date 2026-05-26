using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MeshData
{
    public List<Vector3> vertices;
    public List<int> triangles;

    public MeshData()
    {
        vertices = new List<Vector3>();
        triangles = new List<int>();
    }
}

public class Slicer : MonoBehaviour
{
    public MeshCreator meshCreator;
    public GameObject _tip;
    public GameObject _base;
    // fields present to create infinite slicing plane
    Vector3 _triggerEnterTipPosition;
    Vector3 _triggerEnterBasePosition;
    Vector3 _triggerExitTipPosition;

    public MeshData positiveMesh = new();
    public MeshData negativeMesh = new();

    public List<Vector3> gizmosRed = new();
    public List<Vector3> gizmosBlue = new();

    private List<Vector3> _intersectionPoints = new();


    void OnTriggerEnter(Collider collider)
    {
        _triggerEnterBasePosition = _base.transform.position;
        _triggerEnterTipPosition = _tip.transform.position;
    }

    void OnTriggerExit(Collider collider)
    {
        _triggerExitTipPosition = _tip.transform.position;

        // CREATE INTERSECTION PLANE
        Vector3 side1 = _triggerEnterTipPosition - _triggerEnterBasePosition;
        Vector3 side2 = _triggerExitTipPosition - _triggerEnterBasePosition;
        Vector3 normal = Vector3.Cross(side1, side2).normalized;

        Vector3 planeWorldNorm = normal.normalized;
        Vector3 planeWorldPos = _triggerEnterTipPosition;

        // Create plane and set normal and pos
        Plane plane = new (planeWorldNorm, planeWorldPos);

        // split the triangles
        SplitTriangles(plane, collider.gameObject, planeWorldNorm, planeWorldPos);
    }

    void SplitTriangles(Plane plane, GameObject gameObject, Vector3 planeWorldNorm, Vector3 planeWorldPos)
    {
        var mesh = gameObject.GetComponent<MeshFilter>().mesh;

        for (int i = 0; i < mesh.triangles.Length; i += 3) {
            int index1 = mesh.triangles[i];
            var index2 = mesh.triangles[i + 1];
            var index3 = mesh.triangles[i + 2];

            Transform transform = gameObject.transform;
            Vector3 vert1 = transform.TransformPoint(mesh.vertices[index1]);
            Vector3 vert2 = transform.TransformPoint(mesh.vertices[index2]);
            Vector3 vert3 = transform.TransformPoint(mesh.vertices[index3]);

            bool vert1side = plane.GetSide(vert1);
            bool vert2side = plane.GetSide(vert2);
            bool vert3side = plane.GetSide(vert3);

            Vector3 intersection1 = new();
            Vector3 intersection2 = new();

            // case all verts are on same side
            if (vert1side == vert2side && vert2side == vert3side) {
                bool positiveSide = vert1side;
                // Add the single triangle
                AddTriangle(vert1, vert2, vert3, positiveSide);
            }

            // case vert 1 and 2 are on same side
            else if (vert1side == vert2side)
            {
                intersection1 = CalculateIntersectionPoint(vert2, planeWorldPos, (vert3 - vert2), planeWorldNorm);
                intersection2 = CalculateIntersectionPoint(vert1, planeWorldPos, (vert3 - vert1), planeWorldNorm);

                AddTriangle(vert1, vert2, intersection1, vert1side);
                AddTriangle(vert1, intersection1, intersection2, vert1side);

                AddTriangle(intersection2, intersection1, vert3, !vert1side);
            }

            // case vert 2 and vert 3 are on same side
            else if (vert2side == vert3side)
            {
                intersection1 = CalculateIntersectionPoint(vert3, planeWorldPos, (vert1 - vert3), planeWorldNorm);
                intersection2 = CalculateIntersectionPoint(vert2, planeWorldPos, (vert2 - vert1), planeWorldNorm);

                AddTriangle(vert2, vert3, intersection1, vert2side);
                AddTriangle(vert2, intersection1, intersection2, vert2side);

                AddTriangle(intersection2, intersection1, vert1, vert1side);
            }

            // case vert 3 and vert 1 are on same side
            else if (vert1side == vert3side)
            {
                intersection1 = CalculateIntersectionPoint(vert1, planeWorldPos, (vert2 - vert1), planeWorldNorm);
                intersection2 = CalculateIntersectionPoint(vert3, planeWorldPos, (vert2 - vert3), planeWorldNorm);

                AddTriangle(vert3, vert1, intersection1, vert3side);
                AddTriangle(vert3, intersection1, intersection2, vert3side);

                AddTriangle(intersection2, intersection1, vert2, vert2side);
            }

            _intersectionPoints.Add(intersection1);
            _intersectionPoints.Add(intersection2);
        }
        // fill empty side of mesh
        AddMeshCap();
        // Destory the original mesh
        Destroy(gameObject);
        // Create two new meshes
        Material material = gameObject.GetComponent<MeshRenderer>().material;
        meshCreator.CreateMesh(positiveMesh, material);
        meshCreator.CreateMesh(negativeMesh, material);
        // Clear vert and tri arrays
        positiveMesh.vertices.Clear();
        negativeMesh.vertices.Clear();
        positiveMesh.triangles.Clear();
        negativeMesh.triangles.Clear();
    }

    /// <summary>
    /// Helper method to calculate intersection point of infinite plane and triangle side
    /// </summary>
    /// <param name="P"></param> 
    /// <param name="Q"></param>
    /// <param name="d"></param>
    /// <param name="n"></param>
    /// <returns></returns>
    Vector3 CalculateIntersectionPoint(Vector3 P, Vector3 Q, Vector3 d, Vector3 n)
    {
        float denominator = Vector3.Dot(d, n);
        // NaN check
        if (Mathf.Abs(denominator) < 0.001) return P;
        float t = Vector3.Dot((Q - P), n) / Vector3.Dot(d, n);
        return P + t * d;
    }

    /// <summary>
    /// Adds single triangle (verticies and indexes) to the either postive and negative mesh
    /// </summary>
    void AddTriangle(Vector3 vert1, Vector3 vert2, Vector3 vert3, bool positiveSide)
    {
        // Current mesh to add Triangle to
        MeshData meshData = positiveSide ? positiveMesh : negativeMesh;
        // add verts
        Vector3[] verts = new Vector3[] { vert1, vert2, vert3 };
        foreach (var vert in verts)
        {
            int index = meshData.vertices.IndexOf(vert);
            // if index not found add new vert
            if (index == -1)
            {
                meshData.vertices.Add(vert);
                index = meshData.vertices.Count - 1;
            }
            // add index for triangle
            meshData.triangles.Add(index);
        }
    }

    /// <summary>
    /// Helper method to create the 4 total triangles that cretae a single closing plane of a split mesh
    /// </summary>
    void AddMeshCap()
    {
        // Get center vertex
        Vector3 center = GetCenterVertex();

        for (int i = 0; i < _intersectionPoints.Count; i += 2) {
            var point1 = _intersectionPoints[i];
            var point2 = _intersectionPoints[i + 1];

            // two cases based off of normal
            AddTriangle(point1, point2, center, true);
            AddTriangle(point2, point1, center, true);
        }
    }

    /// <summary>
    /// Helper method to calculate the center vertex shared by the 4 triangles that cap a sliced mesh
    /// Source: https://youtu.be/BVCNDUcnE1o?si=ufY0MKuA0HTiLKVc&t=172
    /// </summary>
    /// <returns></returns>
    Vector3 GetCenterVertex()
    {
        Vector3 startingPoint = _intersectionPoints[0];
        Vector3 furthestPoint = Vector3.zero;
        float distance = 0f;

        foreach (Vector3 point in _intersectionPoints) {
            float currentDistance = Vector3.Distance(startingPoint, point);
            if (currentDistance > distance)
            {
                distance = currentDistance;
                furthestPoint = point;
            }
        }
        return Vector3.Lerp(startingPoint, furthestPoint, 0.5f);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = (Color.red);
        foreach (var gizmos in gizmosRed)
        {
            Gizmos.DrawSphere(gizmos, 0.1f);
        }
        Gizmos.color = Color.blue;
        foreach (var gizmos in gizmosBlue)
        {
            Gizmos.DrawSphere(gizmos, 0.1f);
        }
    }
}
