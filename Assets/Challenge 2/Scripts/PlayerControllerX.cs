using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;

    private float spawnCooldown = 2f; // 2 seconds delay
    private float nextAllowedSpawnTime = 0f;

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog only if cooldown has passed
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextAllowedSpawnTime)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);

            // set the next time the player is allowed to spawn
            nextAllowedSpawnTime = Time.time + spawnCooldown;
        }
    }
}