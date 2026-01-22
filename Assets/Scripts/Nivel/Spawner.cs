using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject preFab;
    public Vector3 spawnReferencePosition;
    public Quaternion spawnRotation;
    public int amountToSpawn;
    public float spawnCadence;
    public float initialWaitTime;

    public void Start()
    {
        StartCoroutine(EnemySpawnerCorrutine());
    }

    private IEnumerator EnemySpawnerCorrutine()
    {
        yield return new WaitForSeconds(initialWaitTime);
        for (int i = 0; i < amountToSpawn; i++)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-spawnReferencePosition.x,spawnReferencePosition.x), spawnReferencePosition.y, spawnReferencePosition.z);
            SpawnEnemy(randomPosition,spawnRotation);
            yield return new WaitForSeconds(spawnCadence);
        }
    
    }
    public void SpawnEnemy(Vector3 enemyPosition, Quaternion rotation) 
    {
        Instantiate(preFab, enemyPosition, rotation);
    
    }
}
