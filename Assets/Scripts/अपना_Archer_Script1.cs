using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class अपना_Archer_Script1 : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject Arrow;
    // Start is called before the first frame update
    void Start()
    {
        //Shoot();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    void Shoot()
    {
        Instantiate(Arrow, (transform.position), Quaternion.identity);
    }
}
