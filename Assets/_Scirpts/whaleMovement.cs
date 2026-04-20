using UnityEngine;

public class WhaleMovement : MonoBehaviour
{
    private PlayerCamouflage playerCamouflage;
    private WhaleBehavior whale;

    private Transform playerTransform;
    private Rigidbody2D rb;

    private float maxSpeed = 400f;
    private float smoothing = 0.001f; // lower = heavier feel

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        whale = GetComponent<WhaleBehavior>();

        GameObject player = GameObject.FindWithTag("Squid");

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



    void FixedUpdate()
    {
        if (playerTransform == null) return;

        if (!playerTransform.gameObject.activeInHierarchy)
        {
            rb.linearVelocity = Vector2.zero; // FULL stop
            return;
        }
        if (playerTransform == null) return;

        bool canSeePlayer = playerCamouflage == null || !playerCamouflage.IsCamouflaged;

        // If not aggro OR can't see player → slow down
        if (whale == null || !whale.IsAggro || !canSeePlayer)
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, smoothing);
            return;
        }

        // Move toward player
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        Vector2 targetVelocity = direction * maxSpeed;

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, smoothing);

        // Flip whale to face player
        Vector3 scale = transform.localScale;

        if (transform.position.x < playerTransform.position.x)
            scale.x = Mathf.Abs(scale.x);
        else
            scale.x = -Mathf.Abs(scale.x);

        transform.localScale = scale;
    }
}