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
    private float spawnInterval;

    void Start()
    {
        // pick first random interval between 3 and 5 seconds
        spawnInterval = Random.Range(3f, 5f);

        // start spawning after the initial delay
        Invoke("SpawnRandomBall", startDelay);
    }

    void SpawnRandomBall()
    {
        // choose a random ball
        int ballIndex = Random.Range(0, ballPrefabs.Length);

        // choose a random spawn position
        Vector3 spawnPos = new Vector3(Random.Range(spawnLimitXLeft, spawnLimitXRight), spawnPosY, 0);

        // spawn the ball
        Instantiate(ballPrefabs[ballIndex], spawnPos, ballPrefabs[ballIndex].transform.rotation);

        // pick a new random interval for the next spawn
        spawnInterval = Random.Range(3f, 5f);

        // schedule the next spawn
        Invoke("SpawnRandomBall", spawnInterval);
    }
}
