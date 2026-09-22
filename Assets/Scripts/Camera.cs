using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Camea : MonoBehaviour
{
    float rotationX = 0;
    float rotationY = 0;

    [SerializeField]

    GameObject player;
    Rigidbody rb;

    [SerializeField]
    Vector3 characterOffset;
    private Vector3 cameraOffset;
    private float cameraRotationZ;

    float shakeProgress = 0;

    [SerializeField]
    float shakeReduce;
    [SerializeField]
    float shakeSpeed;


    public static float mouseSensitivity = 10f;

    void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked;
        rb = player.GetComponent<Rigidbody>();
    }
    void Update()
    {
        CamShake();
        Camera.main.transform.position = player.transform.TransformPoint(cameraOffset);



        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        rotationX += mouseDelta.y * mouseSensitivity*Time.deltaTime;
        rotationY += mouseDelta.x * mouseSensitivity * Time.deltaTime;
        transform.localEulerAngles = new Vector3(-rotationX, rotationY, -cameraRotationZ);
    }

    public void CamShake()
    {
        float shakeAmount = rb.linearVelocity.magnitude;



        shakeProgress += Time.deltaTime * shakeAmount*shakeSpeed;
        if (shakeProgress >= 1)
        {
            shakeProgress -= 1;
        }
        float posY = Mathf.Sin((shakeProgress-Mathf.Floor(shakeProgress*2)/2) * Mathf.PI*2);
        float posX = Mathf.Abs(shakeProgress - 0.5f)*2;

        float rotZ = player.transform.InverseTransformPoint(player.transform.position+rb.linearVelocity).x*0.75f;
        
        Vector3 camShakePos = new Vector3(posX, posY, 0)*shakeAmount/shakeReduce;
        cameraOffset = characterOffset+ camShakePos;
        cameraRotationZ = rotZ;
    }
}
