using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pointerScript : MonoBehaviour
{
    private SpriteRenderer rend;
    public Sprite Normal;
    public Sprite Selected;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;
        rend = gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Cursor.visible = false;
        Vector2 cursorPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = cursorPos;

        if (Input.GetMouseButtonDown(0))
        {
            rend.sprite = Selected;
        }else if (Input.GetMouseButtonUp(0))
        {
            rend.sprite = Normal;
        }
    }
}
