using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class goodwalk : MonoBehaviour
{
    private Rigidbody2D rb;
    private float moveInputH;
    private float moveInputV;
    public int speed;
    private BoxCollider2D hitboxcol;
    //public GameObject hitbox;
    private bool hited;
    public GameObject thief;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = thief.GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        moveInputH = Input.GetAxis("Horizontal");
        moveInputV = Input.GetAxis("Vertical");
        rb.velocity = new Vector2(moveInputH * speed, moveInputV * speed);

        if (moveInputH > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveInputH < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        if (moveInputH != 0 || moveInputV != 0)
        {
            anim.SetBool("walking", true);
        }
        else
        {
            anim.SetBool("walking", false);
        }
    }
}
