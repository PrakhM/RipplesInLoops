using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Defense_Script : MonoBehaviour
{
    public Vector2 mv;
    public float moveSpeed;
    public Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        mv.x = 1;
        rb.MovePosition(rb.position + mv * moveSpeed * Time.deltaTime);
    }
}
