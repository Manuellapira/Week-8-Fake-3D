using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public Vector3 itemPosition;
    private SpriteRenderer spriteRenderer;

    
    public bool consumed = false; // set when hit/collected
    public bool isObstacle = true; // treat as obstacle by default
    public float collisionYClearance = 1.5f; // if player Y > this, they avoid obstacle

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = GetRandomColor();
        }
    }

    private void Update()
    {
        // perspective scale & position
        var perspective = CameraComponent.focalLenth / (CameraComponent.focalLenth + itemPosition.z);
        transform.localScale = Vector3.one * perspective;
        transform.localPosition = new Vector3(itemPosition.x * perspective, itemPosition.y * perspective, transform.localPosition.z);
    }

    private Color GetRandomColor()
    {
        var rRand = Random.Range(0f, 1f);
        var gRand = Random.Range(0f, 1f);
        var bRand = Random.Range(0f, 1f);
        return new Color(rRand, gRand, bRand);
    }
}
