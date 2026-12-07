using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Vector3 respawnPoint;

    Rigidbody2D rb;
    PlayerController controller;
    PlayerLight playerLight;//part of C

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        playerLight = GetComponent<PlayerLight>();
        respawnPoint = transform.position;   // Default rebirth point = Place of birth
    }

    void OnEnable()  { HazardEvents.PlayerHit += OnHitByHazard; }

    void OnDisable() { HazardEvents.PlayerHit -= OnHitByHazard; }

    void OnHitByHazard(GameObject hazard) { Respawn(); }//part of C: electric eel and sea anemone, will send back to place of birth

    void OnTriggerEnter2D(Collider2D other)//Hazard / Checkpoint Tag object for D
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
        controller.ClearStun();
        controller.ResetJumps();
        if (playerLight != null) playerLight.ResetAllLight();
    }
}
