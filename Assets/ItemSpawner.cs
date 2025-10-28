using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ItemSpawner : MonoBehaviour
{
    public Item itemToSpawn;
    public float speed = 300f; // how fast obstacles move toward the player (z decreases)
    public List<Item> items = new List<Item>();
    public Transform parent;
    public float maxHorizontal = 2f;
    public float minHorizontal = -2f;
    public float maxVertical = 0f;
    public float minVertical = 0f;

    // spawn Z (in front of player)
    public float spawnZMin = 400f;
    public float spawnZMax = 800f;
    public float despawnZBehind = -50f; // when item passes behind this z, destroy it

    private void Start()
    {
        if (parent == null) parent = this.transform;
        // spawn repeatedly; tune interval as needed
        InvokeRepeating(nameof(BeginSpawn), 0.6f, 0.35f);
    }

    private void BeginSpawn()
    {
        if (itemToSpawn == null) return;
        var spawnedItem = Instantiate(itemToSpawn, parent);
        spawnedItem.itemPosition = GetRandomLocation();
        items.Add(spawnedItem);
    }

    private Vector3 GetRandomLocation()
    {
        var xRand = Random.Range(minHorizontal, maxHorizontal);
        var yRand = Random.Range(minVertical, maxVertical);
        var zRand = Random.Range(spawnZMin, spawnZMax); // positive Z in front of player
        return new Vector3(xRand, yRand, zRand);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        for (int i = items.Count - 1; i >= 0; i--)
        {
            var item = items[i];
            if (item == null) { items.RemoveAt(i); continue; }

            // Move item toward player by decreasing z
            item.itemPosition = new Vector3(item.itemPosition.x, item.itemPosition.y, item.itemPosition.z - speed * dt);

            // Destroy if consumed or passed behind player
            if (item.consumed || item.itemPosition.z < despawnZBehind)
            {
                Destroy(item.gameObject);
                items.RemoveAt(i);
            }
        }
    }
}
