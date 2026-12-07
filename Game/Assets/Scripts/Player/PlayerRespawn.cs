using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Vector3 respawnPoint;

    Rigidbody2D rb;
    PlayerController controller;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        respawnPoint = transform.position;   // Default rebirth point = Place of birth
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Checkpoint"))
            respawnPoint = other.transform.position;
        else if (other.CompareTag("Hazard"))
            Respawn();
    }

    public void Respawn()
    {
        rb.velocity = Vector2.zero;
        rb.position = respawnPoint;
        transform.position = respawnPoint;
        controller.ResetJumps();
    }
}
