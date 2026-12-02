using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Temp_Parent : MonoBehaviour
{
    //Makes it so you can automatically assign to any pickupable object
    public static Temp_Parent instance { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

}

