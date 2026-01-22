using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovCam : MonoBehaviour
{
    public float velocidad;
    public Vector2 movimientoCamara;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = movimientoCamara.normalized * velocidad * Time.fixedDeltaTime;
        transform.Translate(movement);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
         
    }
}
