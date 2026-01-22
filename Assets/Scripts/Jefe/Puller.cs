using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puller : MonoBehaviour
{
    private PointEffector2D _puller;
    public int repeticiones;
    public int intervalo;


    private void Awake()
    {
        _puller = GetComponent<PointEffector2D>();
        StartCoroutine(CorrutinaPuller());
    }
    
    private IEnumerator CorrutinaPuller()
    {
        yield return new WaitForSeconds(intervalo);
        for (int i = 0; i < repeticiones; i++)
        {
                _puller.forceMagnitude = 20;
                yield return new WaitForSeconds(0.5f);
                _puller.forceMagnitude = -10;
                yield return new WaitForSeconds(intervalo);
        }
    }
}
