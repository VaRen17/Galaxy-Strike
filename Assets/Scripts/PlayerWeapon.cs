using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] GameObject friendlyLaser;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance;

    bool isFiring = false;
    bool canFire = false;
    bool isAllyActive = false;

    void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();
        AimLasers();
    }

    public void OnFire(InputValue value)
    {
        if (canFire) isFiring = value.isPressed;
    }

    void ProcessFiring()
    {
        foreach (GameObject laser in lasers)
        {
            var emissionModule = laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;
        }

        if (isAllyActive)
        {
            var friendlyEmission = friendlyLaser.GetComponent<ParticleSystem>().emission;
            friendlyEmission.enabled = isFiring;
        }
    }

    void MoveCrosshair()
    {
        crosshair.position = Input.mousePosition;
    }

    void MoveTargetPoint()
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimLasers()
    {
        foreach (GameObject laser in lasers)
        {
            Vector3 fireDirection = targetPoint.position - laser.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
        Vector3 fFireDirection = targetPoint.position - friendlyLaser.transform.position;
        Quaternion fRotationToTarget = Quaternion.LookRotation(fFireDirection);
        friendlyLaser.transform.rotation = fRotationToTarget;

    }

    public void ActivateAlly()
    {
        isAllyActive = true;
    }

    public void ToggleFiring()
    {
        canFire = !canFire;
        isFiring = false;
    }

    public void EnableFiring()
    {
        canFire = true;
    }
}