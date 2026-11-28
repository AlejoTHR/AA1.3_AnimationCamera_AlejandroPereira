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
    private float AngleMin = -60;
    private float AngleMax = 60;
    public Transform _cameraTrsfm;
    public Transform _player;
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
        transform.localEulerAngles = new Vector3(MousePosY, 0, 0);
        _player.Rotate(new Vector3(0, MousePosX, 0));
    }



}
