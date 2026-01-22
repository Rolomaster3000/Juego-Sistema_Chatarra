using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NaveEnemigaGrande : MonoBehaviour
{
    public float velocidad;
    public Vector2 direccion;
    public int vidaNave = 3;
    public GameObject preFab;
    public Transform explosion;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Vector2 movement = direccion.normalized * velocidad * Time.deltaTime;
        transform.Translate(movement);

        if (vidaNave == 0)
        {
            Destroy(this.gameObject);
            Instantiate(preFab, explosion.position, Quaternion.identity);
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        vidaNave--;
    }

}
