using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    bool isHolding = false;

    [SerializeField]
    float throwForce = 550f;
    [SerializeField]
    float maxDistance = 3f;
    float distance;

    Temp_Parent Temp_Parent;
    Rigidbody rb;

    Vector3 objPos;
    
    // Start is called before the first frame update
    void Start()
    {
        rb=GetComponent<Rigidbody>();
        Temp_Parent = Temp_Parent.instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (isHolding)
            Hold();
    }

    private void OnMouseDown()
    {
        //pickup
        if (Temp_Parent != null)
        {
            isHolding = true;
            rb.useGravity = false;
            rb.detectCollisions = true;

            this.transform.SetParent(Temp_Parent.transform);
        }
        else
        {
            Debug.Log("temp parent not found");
        }
    }

    private void OnMouseUp()
    {
        //drop
    }

    private void Hold()
    {
        rb.maxLinearVelocity = maxDistance;
        rb.angularVelocity = Vector3.zero;
    }
}
