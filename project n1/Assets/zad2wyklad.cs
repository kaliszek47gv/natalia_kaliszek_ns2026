using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zad2wyklad : MonoBehaviour
{
    public float speed = 5;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");
        transform.position = new Vector3(
            transform.position.x + hor * speed * Time.deltaTime, 
            transform.position.y + ver * speed * Time.deltaTime, 
            transform.position.z);


    }
}
