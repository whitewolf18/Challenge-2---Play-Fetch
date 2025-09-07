using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] ballPrefabs;

    private float spawnLimitXLeft = -22;
    private float spawnLimitXRight = 7;
    private float spawnPosY = 30;

    private float startDelay = 1.0f;
    private float minSpawnTime = 3.0f; // minimum interval
    private float maxSpawnTime = 5.0f; // maximum interval

    private void Start()
    {
        StartCoroutine(SpawnRandomBallRoutine());
    }

    private IEnumerator SpawnRandomBallRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            SpawnRandomBall();

            // random interval between 3 and 5 seconds
            float interval = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnRandomBall()
    {
        int ballIndex = Random.Range(0, ballPrefabs.Length);

        Vector3 spawnPos = new Vector3(Random.Range(spawnLimitXLeft, spawnLimitXRight), spawnPosY, 0);

        Instantiate(ballPrefabs[ballIndex], spawnPos, ballPrefabs[ballIndex].transform.rotation);
    }
}
