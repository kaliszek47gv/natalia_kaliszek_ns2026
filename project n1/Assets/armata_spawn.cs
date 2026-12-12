using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class armata_spawn : MonoBehaviour
{
    public GameObject bullet;
    public Transform shootPoint;

    public float shootSpeed = 10;
    public float rotateSpeed = 10;

    public float maxForce = 20;
    [SerializeField] private float force = 0;
    public float loadingSpeed = 5;


    public Gradient gradient;
    public SpriteRenderer fill;
   
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0,-rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));

        if (Input.GetKey(KeyCode.Space))
        {
            if (force < maxForce)
            {
                force += Time.deltaTime * loadingSpeed;
            }

        }

        fill.color = gradient.Evaluate(force / maxForce);

        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject spawn = Instantiate(bullet, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawn.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up.normalized * shootSpeed * force, ForceMode2D.Impulse);

            force = 0;
        }
    }
}
