using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float livingtime;

    private void Start()
   
    {
        Destroy(this.gameObject,livingtime);
    }
}
