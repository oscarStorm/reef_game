using System;
using UnityEngine;

public class enemy1Movement : MonoBehaviour
{
    private PlayerCamouflage playerCamouflage;

    [field: SerializeField]
    private float speed { get; set; } = 0.2f;
    private Transform playerTransform;
    private Rigidbody2D rb;
    Vector2 move;

    Vector2 playerPos;
    Vector2 turtlePos;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject player = GameObject.FindWithTag("Squid"); // exact name in Hierarchy

        if (player != null)
        {
            playerTransform = player.transform;
            playerCamouflage = player.GetComponent<PlayerCamouflage>();
        }
        else
        {
            Debug.LogError("PlayerObject not found in the scene!");
        }
    }
    // FixedUpdate on timeInterval 
    void FixedUpdate()
    {

        // makes enemies not follow when camoflaged or dead
        if (playerTransform == null) return;
        if (!playerTransform.gameObject.activeInHierarchy) return;

        if (playerCamouflage != null &&
        (playerCamouflage.IsCamouflaged || playerCamouflage.IsHiddenInPlant))
        {
            return;
        }

        Vector3 scale = rb.transform.localScale;

        playerPos = (Vector2)playerTransform.position;

        turtlePos = rb.position;

        move = (playerPos - turtlePos).normalized * speed;
        //makes the turtles stop chasing when the playerObject is no longer active

        if ((playerPos - turtlePos).magnitude < 8.0f)
        {
            rb.MovePosition(rb.position + move * Time.fixedDeltaTime);

            if (turtlePos.x > playerPos.x)
            {
                scale.x = Mathf.Abs(scale.x);  //face right
            }
            else
            {
                scale.x = -Mathf.Abs(scale.x); // face left
            }

            rb.transform.localScale = scale;

        }

        //Debug.Log("Distance to player: " + (playerTransform.position - transform.position).magnitude);


    }

}
