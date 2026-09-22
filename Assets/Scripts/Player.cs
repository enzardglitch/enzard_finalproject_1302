using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public PlayerState playerState = PlayerState.Standing;

    Seat vehicle = null;

    Interactor interactor;
    [SerializeField]
    GameObject interactorObject;
    [SerializeField]
    Rigidbody rb;
    [SerializeField]
    float moveSpeed;
    [SerializeField]
    float manueverSpeed;

    public InputAction o;


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Angel>() != null)
        {
            print("A");
            GameManager.instance.GameOver();
        }
    }

    void Start()
    {
        interactor = interactorObject.GetComponent<Interactor>();
        o.Enable();
    }

    public void UpdateState(PlayerState newState)
    {
        playerState = newState;
    }

    void GetControls()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            switch (playerState)
            {
                case PlayerState.Standing:
                    Interact();
                    break;
                case PlayerState.Sitting:
                    ExitSeat();
                    break;
            }

        }
    }

    public void EnterSeat(Seat seat)
    {

        UpdateState(PlayerState.Sitting);
        vehicle = seat;
        transform.position = vehicle.sitSpot.transform.position;
        transform.rotation = vehicle.sitSpot.transform.rotation;
        rb.isKinematic = true;
        transform.parent = seat.transform;

        vehicle.occupied = true;
    }

    public void ExitSeat()
    {
        UpdateState(PlayerState.Standing);
        transform.position = vehicle.exitSpot.transform.position;
        transform.rotation = vehicle.exitSpot.transform.rotation;
        rb.isKinematic = false;
        transform.parent = null;

        vehicle.occupied = false;
        vehicle = null;

    }


    void Movement()
    {
        float moveX = o.ReadValue<Vector2>().x;
        float moveY = o.ReadValue<Vector2>().y;

        Vector3 realmovement = Camera.main.transform.forward;
        realmovement.y = 0;

        transform.forward = realmovement.normalized;
        rb.AddRelativeForce(new Vector3(moveX, 0, moveY).normalized * moveSpeed * manueverSpeed, ForceMode.Acceleration);
        rb.maxLinearVelocity = moveSpeed;
    }

    void Interact()
    {
        if (interactor.closet == null) { return; }
        IInteractible interactible = interactor.closet.GetComponent<IInteractible>();
        interactible.Interact(gameObject);
    }


    void Update()
    {
        GetControls();
        if (playerState == PlayerState.Standing)
        {
            Movement();
        }
    }
}
