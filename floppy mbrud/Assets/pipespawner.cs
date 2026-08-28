using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipespawner : MonoBehaviour
{
    public GameObject prepipe;
    public float spawnRate;
    private float timer = 0;
    public float heightOffset;
    public logics logic;

    void Start()
    {
       logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logics>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!logic.gameStarted) return;

        if (timer < spawnRate)
    {
        timer += Time.deltaTime;
    }
    else
    {
        SpawnPipe();
        timer = 0;
    }
    
    }

    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(prepipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
    