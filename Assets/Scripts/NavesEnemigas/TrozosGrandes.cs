using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrozosGrandes : MonoBehaviour
{
    public int vidaTrozo = 2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (vidaTrozo == 0)
        {
            Destroy(this.gameObject);
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        vidaTrozo--;
    }
}
