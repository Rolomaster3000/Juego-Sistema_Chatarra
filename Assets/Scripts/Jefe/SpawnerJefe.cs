using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerJefe : MonoBehaviour
{
    public int cantidadSpawn;
    public GameObject preFab;
    public Vector2 spawner;
    public float intervalo;

    private void Start()
    {
        StartCoroutine(CorutinaSpawner());
    }

    private void Update()
    {
        /*if (Input.GetKeyDown("space"))
        {
            SpawnerEnemigosJefe();
        }*/
    }

    IEnumerator CorutinaSpawner()
    {
        //yield return new WaitForSeconds(0);
        for (int i = 0; i < cantidadSpawn; i++)
        {
            Vector2 randomPos = new Vector2(Random.Range(-spawner.x,spawner.x),spawner.y);
            SpawnerEnemigosJefe(randomPos);
            yield return new WaitForSeconds(intervalo);
        }
    }

    public void SpawnerEnemigosJefe(Vector2 poscicion)
    {
        Instantiate(preFab,poscicion,Quaternion.identity);
    }
}
