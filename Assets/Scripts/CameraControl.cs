using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("------Following------")]
    public Transform cameraTarget;
    public Vector3 positionOffset;
    public float followPosition;
    public float followRotation;

    private void Update()
    {
        
        // FOLLOW OBJECT POSITION
        transform.position = Vector3.Lerp(transform.position, cameraTarget.position + positionOffset, followPosition);
        // FOLLOW OBJECT ROTATIO
        transform.rotation = Quaternion.Lerp(transform.rotation, cameraTarget.rotation, followRotation);
    }


}
