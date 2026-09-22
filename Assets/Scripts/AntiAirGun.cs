using UnityEngine;
using UnityEngine.InputSystem;

public class AntiAirGun : MonoBehaviour
{
    [SerializeField]
    GameObject bulletPrefab;

    [SerializeField]
    GameObject turret;
    [SerializeField]
    GameObject gun;
    [SerializeField]
    GameObject bulletPoint;
    [SerializeField]
    GameObject seatObject;
    Seat seat;
    [SerializeField]
    GameObject gunSoundObject;
    AudioSource gunSound;
    ParticleSystem muzzleFlash;
    [SerializeField]
    GameObject smokeObject;
    ParticleSystem smoke;


    double lastFired = 0;
    bool gunReady = false;

    [SerializeField]
    float coolDown;

    [SerializeField]
    float rotateSpeedX;
    [SerializeField]
    float rotateSpeedY;

    public InputAction input;

    bool mouseHolding = false;

    void Start()
    {
        seat = seatObject.GetComponent<Seat>();
        input.Enable();

        gunSound = gunSoundObject.GetComponent<AudioSource>();
        muzzleFlash = bulletPoint.GetComponent<ParticleSystem>();
        smoke = smokeObject.GetComponent<ParticleSystem>();
    }

    void Turn()
    {
        Vector3 targetDirection = Camera.main.transform.forward;

        Vector3 directionY = new Vector3(targetDirection.x, 0, targetDirection.z);

        Quaternion angleY = Quaternion.LookRotation(directionY);

        float pitch = -Mathf.Asin(Mathf.Clamp(targetDirection.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
        Quaternion pitchTarget = Quaternion.Euler(pitch, 0f, 0f);


        turret.transform.rotation = Quaternion.Slerp(
            turret.transform.rotation,
            angleY,
            rotateSpeedY * Time.deltaTime
        );
        gun.transform.localRotation = Quaternion.Slerp(
            gun.transform.localRotation,
            pitchTarget,
            rotateSpeedX * Time.deltaTime
        );
    }

    void UpdateMouse()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            mouseHolding = true;
        }
        else
        {
            mouseHolding = false;

        }
    }

    void Fire()
    {
        if((Time.time-lastFired)>coolDown) { gunReady = true; }
        if (gunReady == false) { return; }
        gunReady = false;
        lastFired = Time.time;

        GameObject bullet = Instantiate(bulletPrefab, bulletPoint.transform.position, bulletPoint.transform.rotation, null );
        Rigidbody bulletRB = bullet.GetComponent<Rigidbody>();

        bulletRB.AddRelativeForce(new Vector3(0, 0, 500), ForceMode.Impulse);
        Destroy(bullet, 5);

        gunSound.PlayOneShot(gunSound.clip);
        muzzleFlash.Emit(20);
        smoke.Emit(10);
    }


    void Update()
    {
        if (seat.occupied == false) { return; }
        Turn();
        UpdateMouse();
        if (mouseHolding == true && Time.timeScale > 0)
        {
            Fire();
        }
    }
}
