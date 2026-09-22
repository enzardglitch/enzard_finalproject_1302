using NUnit.Framework;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    List<GameObject> interactInRange = new();
    public GameObject closet = null;
    Player player;
    [SerializeField]
    Canvas worldCanvas;
    [SerializeField]
    GameObject panel;  
    [SerializeField]
    GameObject playerCharacter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = playerCharacter.GetComponent<Player>();
    }

    void OnTriggerEnter(Collider others)
    {
        GameObject stuff = others.gameObject;
        if (stuff.GetComponent<IInteractible>() == null) { return; }
        interactInRange.Add(stuff);
        print("hi");
        print(interactInRange);
    }

    void OnTriggerExit(Collider others)
    {
        GameObject stuff = others.gameObject;
        if (interactInRange.Contains(stuff))
        {
            print("bye");
            interactInRange.Remove(stuff);
        }
        print(interactInRange);
    }

    void UpdateInteractCanvas()
    {
        if (interactInRange.Count > 0)
        {
            foreach (GameObject other in interactInRange)
            {
                bool valid = false;
                if (closet == null)
                {
                    valid = true;
                }
                else
                {
                    if (other == null) { continue; }
                    if (Vector3.Distance(other.transform.position, transform.position) < Vector3.Distance(closet.transform.position, transform.position))
                    {
                        valid = true;
                    }
                }
                if (valid == true)
                {
                    closet = other;
                }
            }
        }
        else
        {
            if (closet != null) { closet = null; }
        }

        if (closet != null)
        {
            panel.SetActive(true);
            worldCanvas.transform.position = closet.transform.position;
            Vector3 lookTarget = new Vector3(Camera.main.transform.position.x, worldCanvas.transform.position.y, Camera.main.transform.position.z);
            worldCanvas.transform.LookAt(lookTarget);
            worldCanvas.transform.rotation *= Quaternion.Euler(0, 180f, 0);
        }
        else
        {
            panel.SetActive(false);

        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateInteractCanvas();
    }

}
