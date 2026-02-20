using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickUp : MonoBehaviour
{
    private Animator anim;
    public GameObject paixths;
    private float a;
    private SpriteRenderer spr;

    public Material picked;
    public Material normal;

    private float time = 0.1f;

    void Start()
    {
        spr = gameObject.GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        a = Vector2.Distance(paixths.transform.position, transform.position);
    }

    void OnMouseExit()
    {
        spr.material = normal;
        time = 0.1f;
    }

    void OnMouseOver()
    {
        if (a < 1.5f)
        {
            
            anim.SetTrigger("pick");
            
            if (time >= 0)
            {
                spr.material = picked;
                time -= Time.deltaTime;
            }
        }

        if (time <= 0)
        {
            spr.material = normal;
        }
        if (Input.GetMouseButtonDown(0) && a < 1.5f)
        {
            Destroy(gameObject);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log(a);
        }
    }
    
}
