using UnityEngine;

public class ObjectPickup : MonoBehaviour
{
    public float pickupRange = 3f;
    public Transform holdPoint;
    public KeyCode pickupKey = KeyCode.E;

    private GameObject heldObject;
    private Rigidbody heldRb;

    void Update()
    {
        if (Input.GetKeyDown(pickupKey))
        {
            if (heldObject == null)
            {
                TryPickup();
            }
            else
            {
                DropObject();
            }
        }
    }

    void TryPickup()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                heldObject = hit.collider.gameObject;
                heldRb = heldObject.GetComponent<Rigidbody>();

                heldRb.useGravity = false;
                heldRb.isKinematic = true;

                heldObject.transform.position = holdPoint.position;
                heldObject.transform.parent = holdPoint;
            }
        }
    }

    void DropObject()
    {
        heldObject.transform.parent = null;

        heldRb.useGravity = true;
        heldRb.isKinematic = false;

        heldObject = null;
        heldRb = null;
    }
}