using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GenericGun : MonoBehaviour
{
    [Header("Weapon")]
    public int clipMax = 30;
    public int clipCurrent = 30;
    public bool automatic = true;
    [Min(1f/60f)]
    public float fireRate = 0.1f;
    public float reloadTime = 0.5f;
    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public GameObject bullet;
    [Header("Animation")]
    public float positionRecover;
    public float rotationRecover;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;
    Vector3 originalPosition;
    Quaternion originalRotation;


    // ADDED //
    [Header("------SHOTING------")]
    InputSystem_Actions input;
    public float TimerShoot;
    public float TimerReload;
    [Header("------AIM------")]
    public LayerMask layersDetect;
    public float RealAimDistance;
    public Image _Aim;
    public Camera _camera;
    public GameObject[] BulletPool;

    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        // INPUT
        input = new InputSystem_Actions();
        input.Enable();
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalPosition, positionRecover * Time.deltaTime);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, rotationRecover * Time.deltaTime);



        // REAL AIM POSITION //
        RaycastHit hit;
        transform.InverseTransformDirection(firePoint.position); // SET TO WOLRD POSITION
        Debug.DrawRay(firePoint.position, firePoint.forward * RealAimDistance, Color.red);
        if (Physics.Raycast(firePoint.position, firePoint.forward, out hit, RealAimDistance, layersDetect)) // IF HITS SOMETHING; AIM
        {
            _Aim.rectTransform.position = RectTransformUtility.WorldToScreenPoint(_camera, hit.point); // LOCATES 3D HIT WORLD LOCATION TO UI POSITION
        }
        else // IF NOT HITS; AIM IN GENERAL DIRECTION
        {
            _Aim.rectTransform.position = RectTransformUtility.WorldToScreenPoint(_camera, firePoint.forward * RealAimDistance);// LOCATES 3D WORLD DIRECTION TO UI POSITION
        }



        // IS AUTOMATIC
        if (!automatic)
        {
            // SHOOT ONE BY ONE
            if (input.Player.Shoot.WasPerformedThisFrame())
            {
                Fire();
            }
        }

        // IS NOT AUTOMATIC
        else
        {
            if (input.Player.Shoot.IsPressed())
            {
                // WHILE IS PRESSED, ADD TO TIMER
                TimerShoot += Time.deltaTime;
                // IF TIMER MEETS FIRE RATE, SHOOT AND RESET TIMER
                if (TimerShoot >= fireRate)
                {
                    Fire();
                    TimerShoot = 0;
                }
            }
            // IF IS RELEASED, RESET TIMER
            else if (input.Player.Shoot.WasCompletedThisFrame())
            {
                TimerShoot = 0;
            }
        }

        // IF NO AMMO LEFT
        if(clipCurrent == 0)
        {
            // RELOAD TIME
            TimerReload += Time.deltaTime;
            // WHEN RELOAD TIME IS DONE
            if(TimerReload >= reloadTime)
            {
                clipCurrent = clipMax; // REFILL CLIP
                TimerReload = 0; // RESET TIMER
            }

        }

    }
    public void Fire()
    {
        // NEEDS AMMO TO SHOOT
        if(clipCurrent > 0)
        {
            clipCurrent--;
            Destroy(Instantiate(bullet, firePoint.position, firePoint.rotation), 10);
            StartCoroutine(Knockback_Corutine());
        }

    }
    IEnumerator Knockback_Corutine()
    {
        yield return null;
        transform.localPosition -= new Vector3(Random.Range(-knockbackPosition.x, knockbackPosition.x), Random.Range(0, knockbackPosition.y), Random.Range(-knockbackPosition.z, -knockbackPosition.z * .5f));
        transform.localEulerAngles -= new Vector3(Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x), Random.Range(-knockbackRotation.y, knockbackRotation.y), Random.Range(-knockbackRotation.z, knockbackRotation.z));
    }
}
