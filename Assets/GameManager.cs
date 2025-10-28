using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerController player;
    public ItemSpawner spawner;

    // collision tuning
    public float hitZRange = 20f; // how close in z the obstacle must be to hit
    public float laneTolerance = 0.6f; // allow small x difference
    public float obstacleAvoidHeight = 1.4f; // if player y > this they avoid the obstacle

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (player == null || spawner == null) return;

        // iterate items and check collision
        for (int i = spawner.items.Count - 1; i >= 0; i--)
        {
            var item = spawner.items[i];
            if (item == null || !item.isObstacle) continue;
            if (item.consumed) continue;

            // Z distance check
            float dz = Mathf.Abs(item.itemPosition.z - player.PlayerZ);
            if (dz > hitZRange) continue;

            // Lane check: compare item's x against player's lane x
            float playerLaneX = player.GetLaneX(player.PlayerLane);
            float dx = Mathf.Abs(item.itemPosition.x - playerLaneX);
            if (dx > laneTolerance) continue;

            // Vertical check: if player y is high enough to clear obstacle, skip hit
            if (player.PlayerY > obstacleAvoidHeight || player.PlayerY > item.collisionYClearance)
            {
                // player jumped over it
                // optionally mark item consumed or let it pass
                item.consumed = true;
                continue;
            }

            // if we got here, it's a hit
            if (player.IsVulnerable)
            {
                player.TakeDamage(5f);
                item.consumed = true;
            }
        }
    }
}
