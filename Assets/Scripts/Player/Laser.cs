using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed;
    public Vector2 direccion;
    
    
    void Update()
    {
        Vector2 movement = direccion.normalized * speed * Time.deltaTime;
        transform.Translate(movement);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
    }
}   
