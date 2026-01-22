using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TentaculoJefe : MonoBehaviour
{
    public int vidaTentaculo = 5;
    public GameObject jefe;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        vidaTentaculo--;
        if (vidaTentaculo==0)
        {
            Destroy(gameObject);
        }
        jefe.GetComponent<Jefe>().vidaJefe--;
    }
}
