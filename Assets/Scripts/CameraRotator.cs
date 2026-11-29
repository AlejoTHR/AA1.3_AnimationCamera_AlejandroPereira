using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotator : MonoBehaviour
{
    // GET INPUT SYSTEM
    public InputSystem_Actions _input;

    [Header("ROTATE")]
    private float MousePosX;
    private float MousePosY;
    public float SensibilityX;
    public float SensibilityY;
    public float AngleMin = -60;
    public float AngleMax = 60;

    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();

        // MOUSE IS CENTERED AND ERASED FROM THE SCREEN
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {
        // GET MOUSE POSITION * SENSITIVITY
        MousePosY += -Mouse.current.delta.ReadValue().y * SensibilityY;
        MousePosX = Mouse.current.delta.ReadValue().x * SensibilityX;
    }
    private void LateUpdate()
    {
        // CLAMPS MOUSE Y VALUES BETWEEN MAX AND MIN
        MousePosY = Mathf.Clamp(MousePosY, AngleMin, AngleMax);


        // ROTATES CAMERA
        transform.localEulerAngles = new Vector3(MousePosY, transform.localEulerAngles.y, 0);
        transform.Rotate(new Vector3(transform.localEulerAngles.x, MousePosX,0));
    }



}
