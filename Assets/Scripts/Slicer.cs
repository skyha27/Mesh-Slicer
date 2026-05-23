using UnityEngine;

public class Slicer : MonoBehaviour
{
    public GameObject _tip;
    public GameObject _base;
    // fields present to create infinite slicing plane
    Vector3 _triggerEnterTipPosition;
    Vector3 _triggerEnterBasePosition;
    Vector3 _triggerExitTipPosition;
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void HelperMethod()
    {
        
    }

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

        // tranfer our slicing plane's normal and position from slicer's local space to world space
        Vector3 planeWorldNormal = (collider.gameObject.transform.localToWorldMatrix.transpose * normal).normalized;
        Vector3 planeWorldPosition = collider.gameObject.transform.InverseTransformPoint(_triggerEnterTipPosition);

        // Create plane and set normal and pos
        Plane plane = new ();
        plane.SetNormalAndPosition(planeWorldNormal, planeWorldPosition);

        // split the triangles
        SplitTriangles(plane, collider.gameObject, planeWorldNormal, planeWorldPosition);
    }

    void SplitTriangles(Plane plane, GameObject gameObject, Vector3 planeWorldNormal, Vector3 planeWorldPosition)
    {
        var mesh = gameObject.GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.triangles.Length; i += 3) {
            int index1 = mesh.triangles[i];
            var index2 = mesh.triangles[i + 1];
            var index3 = mesh.triangles[i + 2];

            Vector3 vert1 = mesh.vertices[index1];
            Vector3 vert2 = mesh.vertices[index2];
            Vector3 vert3 = mesh.vertices[index3];

            bool vert1side = plane.GetDistanceToPoint(vert1) >= 0 ? true : false;
            bool vert2side = plane.GetDistanceToPoint(vert2) >= 0 ? true : false;
            bool vert3side = plane.GetDistanceToPoint(vert3) >= 0 ? true : false;

            Debug.Log(
    $"v1: {plane.GetDistanceToPoint(vert1)} | " +
    $"v2: {plane.GetDistanceToPoint(vert2)} | " +
    $"v3: {plane.GetDistanceToPoint(vert3)}"
);

            // case all verts are on same side
            if (vert1side == vert2side && vert2side == vert3side) {

            }

            // solve for intersection points; help: page 168 on graphics textbook
            // case vert 1 and 2 are on same side
            if (vert1side == vert2side)
            {
                //ray 2 -> ray 3 (clockwise order matters)
                Vector3 side1 = vert3 - vert2;
                float t = Vector3.Dot(planeWorldPosition - vert2, planeWorldNormal) / Vector3.Dot(side1, planeWorldNormal);
                Vector3 intersection1 = planeWorldPosition + t * side1;
            }
        }
    }
}
