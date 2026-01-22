using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparosJefe : MonoBehaviour
{
    public int cantidad;
    public float tiempoEntreDisparo;
    public Vector2 direccion;
    public GameObject preFab;

   

    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            Instantiate(preFab, direccion, Quaternion.identity);
        }
    }
}
