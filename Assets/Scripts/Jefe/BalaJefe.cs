using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalaJefe : MonoBehaviour
{
    public float speed;
    public Vector2 _direccion;
    private Rigidbody2D _rigidBody;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();   
        
    }
    private void FixedUpdate()
    {
        MovimientoBala(_direccion);
    }
    public void MovimientoBala(Vector2 direccion)
    {
        
    }
}
