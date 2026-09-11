using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    Rigidbody rb;
    [SerializeField]
    float moveSpeed;
    [SerializeField]
    float manueverSpeed;

    void Start()
    {
        o.Enable();
    }
    public InputAction o;
    void Update()
    {

        float moveX = o.ReadValue<Vector2>().x;
        float moveY = o.ReadValue<Vector2>().y;

        Vector3 realmovement = Camera.main.transform.forward;
        realmovement.y = 0;

        transform.forward = realmovement.normalized;
        rb.AddRelativeForce(new Vector3(moveX, 0, moveY).normalized*moveSpeed*manueverSpeed, ForceMode.Acceleration);
        rb.maxLinearVelocity = moveSpeed;
    }
}
