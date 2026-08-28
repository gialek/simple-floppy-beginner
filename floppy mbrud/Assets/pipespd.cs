using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipespd : MonoBehaviour
{
    public float movspeed;
    public float deadzone;
    void Start()
    {
        
    }

    void Update()
    {
        transform.position = transform.position + (Vector3.left * movspeed * Time.deltaTime);
        
        if (transform.position.x < deadzone)
        {
            Debug.Log("Ilang");
            Destroy(gameObject);
        }
    }
}
