using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Slicer : MonoBehaviour
{
    public MeshCreator meshCreator;
    public GameObject _tip;
    public GameObject _base;
    // fields present to create infinite slicing plane
    Vector3 _triggerEnterTipPosition;
    Vector3 _triggerEnterBasePosition;
    Vector3 _triggerExitTipPosition;

    List<Vector3> positiveVerts = new();
    List<Vector3> negativeVerts = new();
    List<int> positiveTris = new();
    List<int> negativeTris = new();

    public List<Vector3> gizmos = new();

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

            // case all verts are on same side
            if (vert1side == vert2side && vert2side == vert3side) {

            }

            // solve for intersection points; help: page 168 on graphics textbook
            // case vert 1 and 2 are on same side
            if (vert1side == vert2side)
            {
                //ray 2 -> ray 3 (clockwise order matters)
                var Q1 = planeWorldPos;
                var n1 = planeWorldNorm;
                var P1 = vert2;
                var d1 = vert3 - vert2;
                float t1 = Vector3.Dot((Q1-P1),n1) / Vector3.Dot(d1,n1);
                Vector3 intersection1 = P1 + t1*d1;
                gizmos.Add(intersection1);

                //ray 3 -> ray 1 (clockwise order matters)
                var Q2 = planeWorldPos;
                var n2 = planeWorldNorm;
                var P2 = vert3;
                var d2 = vert1 - vert3;
                float t2 = Vector3.Dot((Q2 - P2), n2) / Vector3.Dot(d2, n2);
                Vector3 intersection2 = P2 + t2 * d2;
                gizmos.Add(intersection2);

                // create new winding order triangles
                // TODO: PAY ATTENTION TO WINDING ORDER
                // top tri

                
            }
        }
        // After postive and negative vertex and tri arrays have been created
        // destory collision mesh and create two new ones
        meshCreator.CreateMesh(positiveVerts.ToArray(), positiveTris.ToArray());
        meshCreator.CreateMesh(negativeVerts.ToArray(), negativeTris.ToArray());
        // clear vert and tri arrays?
    }

    void AddTriangle(Vector3 vert1, Vector3 vert2, Vector3 vert3, List<Vector3> verticies, List<int> triangles)
    {
        // add verts
        foreach (var vert in new Vector3[] { vert1, vert2, vert3 })
        {
            int index = verticies.IndexOf(vert);
            // if index not found add new vert
            if (index == -1)
            {
                verticies.Add(vert);
                index = verticies.Count - 1;
            }
            // add index for triangle
            triangles.Add(index);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = (Color.red);
        foreach (var gizmos in gizmos)
        {
            Gizmos.DrawSphere(gizmos, 0.1f);
        }
    }
}
