using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Seat : MonoBehaviour, IInteractible
{
    public bool occupied = false;
    public GameObject sitSpot;
    public GameObject exitSpot;

    public void Interact(GameObject interactor)
    {
       Player player = interactor.GetComponent<Player>();
        if (player == null) { return; }

        player.EnterSeat(this);
    }
}
