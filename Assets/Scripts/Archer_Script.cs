using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_Script : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject Arrow;
    public Vector2 mv;
    public float moveSpeed;
    GameObject plt1;
    /*public GameObject plt2;
    public GameObject plt3;
    public GameObject plt4;
    public GameObject plt5;
    public GameObject plt6;
    public GameObject plt7;
    public GameObject plt8;
    public GameObject plt9;
    public GameObject plt10;
    public GameObject plt11;
    public GameObject plt12;
    public GameObject plt13;
    public GameObject plt14;
    public GameObject plt15;
    public GameObject plt16;*/
    public Vector3 target;
    int n = 0;
    // Start is called before the first frame update
    void Start()
    {
        
        
        Shoot();
    }

    // Update is called once per frame
    void Update()
    {
        plt1 = GameObject.Find("Platform").transform.GetChild(0).gameObject;
        GameObject[] plt = {plt1/*,plt2,plt3,plt4,plt5,plt6,plt7,plt8,plt9,plt10,plt11,plt12,plt13,plt14,plt15,plt16*/};

        print(plt[n].GetComponent<pltscript>().occupied);
        if(plt[n].GetComponent<pltscript>().occupied)
        {
            //print("detected"+n);
            target = plt[n].transform.position;
        }
        else if(n<1)
        {
            //print("not detected"+n);
            n++;
        }
        else{n=0;}
    }

    void FixedUpdate()
    {
        
        mv.x = 1;
        rb.MovePosition(rb.position + mv * moveSpeed * Time.deltaTime);
    }

    void Shoot()
    {
        Instantiate(Arrow, (transform.position), Quaternion.identity);
    }
}
