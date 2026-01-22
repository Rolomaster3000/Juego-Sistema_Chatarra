using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NaveEnemiga : MonoBehaviour
{
    public float velocidad;
    public Vector2 direccion;
    public GameObject preFab;
    public Transform explosion;

    void Update()
    {

        Vector2 movement = direccion.normalized * velocidad * Time.deltaTime;
        transform.Translate(movement);

    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
        Instantiate(preFab, explosion.position, Quaternion.identity);
    }
}
