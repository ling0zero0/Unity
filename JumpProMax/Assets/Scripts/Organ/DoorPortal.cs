using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorPortal : MonoBehaviour
{
    [SerializeField] private Transform destination;//目的地

    public Transform GetDestionation()
    {
        return destination;

    }
}
