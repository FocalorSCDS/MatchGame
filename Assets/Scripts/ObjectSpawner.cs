using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefab Settings")]
    public GameObject[] itemPrefabs; // Drag all your clickable item prefabs here
    
    [Header("Spawn Settings")]
    public Transform[] spawnPoints; // Define where items can spawn
    public int itemsPerRound = 10; // How many items to spawn each round
    
    [Header("References")]
    public ScoreManager scoreManager;
    
    private List<GameObject> activeItems = new List<GameObject>();
    private int totalItemsCollected = 0;
    
    void Start()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return;
        }
        
        SpawnNewRound();
    }
    
    public void OnItemCollected()
    {
        totalItemsCollected++;
        
        // Check if all items are collected (all inactive)
        bool allCollected = true;
        foreach (GameObject item in activeItems)
        {
            if (item.activeSelf)
            {
                allCollected = false;
                break;
            }
        }
        
        if (allCollected)
        {
            Debug.Log("All items collected! Spawning new round...");
            Invoke("SpawnNewRound", 1f); // Wait 1 second before spawning new round
        }
    }
    
    void SpawnNewRound()
    {
        // Clear old items
        foreach (GameObject item in activeItems)
        {
            Destroy(item);
        }
        activeItems.Clear();
        
        // Get random spawn positions
        List<Transform> availableSpawnPoints = new List<Transform>(spawnPoints);
        availableSpawnPoints = availableSpawnPoints.OrderBy(x => Random.value).ToList();
        
        // Spawn items at random positions
        int itemsToSpawn = Mathf.Min(itemsPerRound, availableSpawnPoints.Count);
        
        for (int i = 0; i < itemsToSpawn; i++)
        {
            // Pick a random prefab
            GameObject prefabToSpawn = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            
            // Spawn at the spawn point
            GameObject newItem = Instantiate(prefabToSpawn, availableSpawnPoints[i].position, availableSpawnPoints[i].rotation);
            
            // Get the Click component and link it to this spawner
            Click clickComponent = newItem.GetComponent<Click>();
            if (clickComponent != null)
            {
                clickComponent.spawner = this;
            }
            
            activeItems.Add(newItem);
        }
        
        totalItemsCollected = 0;
    }
}