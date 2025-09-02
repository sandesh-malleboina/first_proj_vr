using System;
using UnityEngine;

public class orbit : MonoBehaviour  //derived from unity
{

    //private float rotation_speed = 50f;

    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start() 
    //{
    //    Debug.Log("started orbiting...");

    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    transform.rotation()

    //}


    public float rotationSpeed = 50f; // degrees per second

    void Update()
    {
        // Build a rotation for this frame (around Y-axis)
        Quaternion deltaRotation = Quaternion.Euler(0f, rotationSpeed * Time.deltaTime, 0f);

        // Apply it to current rotation
        transform.rotation = transform.rotation * deltaRotation;
    }
}
