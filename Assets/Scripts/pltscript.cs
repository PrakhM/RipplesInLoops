using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pltscript : MonoBehaviour
{
    public bool occupied = false;
    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnTriggerEnter2D()
    {
        occupied = true;
    }
    void OnTriggerExit2D()
    {
        occupied = false;
    }
}
