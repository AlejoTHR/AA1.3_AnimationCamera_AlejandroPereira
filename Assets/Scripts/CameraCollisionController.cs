using UnityEditor.Rendering;
using UnityEngine;

public class CameraCollisionController : MonoBehaviour
{
    [Header("------COLLISION------")]
    public Camera _camera;

    public float SphereRadius;
    public float RayDistance;
    public LayerMask DetectLayers;


    private void FixedUpdate()
    {
        //INCOMPLETE
        RaycastHit hit;
        Debug.DrawRay(transform.position, _camera.transform.position - transform.position); // DEBUG SPEHRECAST
        if (Physics.SphereCast(transform.position, SphereRadius, _camera.transform.position - transform.position, out hit, RayDistance, DetectLayers))
        {
            _camera.transform.position = hit.point;
        }
        else
        {

        }


    }
    private void OnDrawGizmos()
    {
        //Gizmos.DrawRay(transform.position, RayDirection);
        Gizmos.DrawWireSphere(_camera.transform.position, SphereRadius);
    }
}
