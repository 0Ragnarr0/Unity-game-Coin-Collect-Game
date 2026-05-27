using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    //assign coin prefab in coin spawner inspector
    public GameObject coinPrefab;
    
    public float spawnRangeX = 10.0f;
    public float spawnRangeZ = 10.0f;
    public int coinCount = 10;
    // Start is called before the first frame update
    void Start()
    {

        
        for(int i = 0;i < coinCount; i++){
            float randomX = Random.Range(
                -spawnRangeX,spawnRangeX
            );
            float randomZ = Random.Range(
                -spawnRangeZ,spawnRangeZ
            );

            Vector3 spawnPosition = new Vector3(randomX,0.5f,randomZ);
            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
