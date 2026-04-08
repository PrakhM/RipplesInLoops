using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Control : MonoBehaviour
{
    public GameObject Cart;
    public GameObject Archer;
    public GameObject Defense;
    // Start is called before the first frame update
    void Start()
    {
        Level1();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Level1()
    {
        //Instantiate(Cart, new Vector3(-6.32f, -2.35f, 0), Quaternion.identity);
        Instantiate(Archer, new Vector3(-6.32f, -2.35f, 0), Quaternion.identity);
    }
}
