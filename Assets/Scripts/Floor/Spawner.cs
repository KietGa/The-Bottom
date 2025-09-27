using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float minSpawnTime;
    [SerializeField] private float maxSpawnTime;
    private float spawnIntervelTime;
    private float timeCounter;

    private void Start()
    {
        spawnIntervelTime = Random.Range(minSpawnTime, maxSpawnTime);
    }

    private void Update()
    {
        timeCounter += Time.deltaTime;

        if (timeCounter >= spawnIntervelTime)
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        timeCounter = 0;
        spawnIntervelTime = Random.Range(minSpawnTime, maxSpawnTime);
        Instantiate(Resources.Load<Enemy>("Zombie"), transform.position, transform.rotation, transform);
    }
}
