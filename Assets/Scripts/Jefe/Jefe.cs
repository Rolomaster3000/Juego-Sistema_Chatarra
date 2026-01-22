using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jefe : MonoBehaviour
{
    public int vidaJefe;
    public GameObject puller1, puller2;

    private void FixedUpdate()
    {
        if (vidaJefe == 0)
        {
            Destroy(gameObject);
        }
        else if (vidaJefe <= 7)
        {
            puller1.SetActive(true);
            puller2.SetActive(true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        vidaJefe--;
    }
}
