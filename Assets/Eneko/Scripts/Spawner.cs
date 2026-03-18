using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject cube;
    public List<GameObject> pool;
    private int indexPool = 5;
    private float spawnRate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AddToPool(indexPool);
    }

    // Update is called once per frame
    void Update()
    {
        spawnRate += Time.deltaTime;
        if (spawnRate <= 3)
        {
            SpawnCube();
            spawnRate = 0;
        }
    }

    void AddToPool(int index)
    {
        for (int i = 0; i < index; i++)
        {
            GameObject newCube = Instantiate(cube);
            newCube.SetActive(false);
            pool.Add(newCube);
        }
    }

    void SpawnCube()
    {
        for (int i = 0; i < pool.Count; i++) {
            if (pool[i] == null) {
                AddToPool(1);
                pool[i].transform.position = new Vector3(Random.Range(-5, 5), transform.position.y, transform.position.z);
                pool[i].gameObject.SetActive(true);
            }
            pool[i].transform.position = new Vector3(Random.Range(-5, 5), transform.position.y, transform.position.z);
            pool[i].gameObject.SetActive(true);
        }
    }
}
