using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class burung : MonoBehaviour
{
    public Rigidbody2D myRigidbody2D;
    public float power;
    public logics logic;
    public bool isdead = false;
    private float defaultGravity;
    public AudioSource fail;

    
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logics>();
        defaultGravity = myRigidbody2D.gravityScale;
        myRigidbody2D.gravityScale = 0;
    }

    void Update()
    {
        if (!logic.gameStarted) return; 

        if (myRigidbody2D.gravityScale == 0)
        {
        myRigidbody2D.gravityScale = defaultGravity; 
        }

        if (Input.GetKeyDown(KeyCode.Space) && isdead == false)
        {
            myRigidbody2D.velocity = Vector2.up * power;
        }

        if (transform.position.y > 5.6)
        {
            logic.gameover();
            isdead = true;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isdead) return;
        
        logic.gameover();
        isdead = true;
        myRigidbody2D.AddTorque(50f);
        fail.Play();
    }
}
