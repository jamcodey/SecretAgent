using System;
using UnityEngine;

public class Bag : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 50f;
    private void Update()
    {
        RotateOnY();
    }

    private void RotateOnY()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
