using Unity.VisualScripting;
using UnityEngine;

public class WhaleBehavior : MonoBehaviour
{
    private float attackRange = 15f;
    [SerializeField] private Transform headPoint;

    private Transform playerTransform;
    private Animator animator;
    private PlayerCamouflage playerCamouflage;
    public bool IsAggro { get; private set; }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Squid");
        if (player != null)
        {
            playerTransform = player.transform;
            playerCamouflage = player.GetComponent<PlayerCamouflage>();
        }

        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        //checks to see if the player exists and if the headpoint exists
        if (playerTransform == null || headPoint == null) return;

        //distance the player is from the whales head
        float distance = Vector2.Distance(headPoint.position, playerTransform.position);
        //canSeePlayer is true if playerCamouflage doesnt existm or the player is not currently camouflaged.
        bool canSeePlayer = playerCamouflage == null || !playerCamouflage.IsCamouflaged;

        if (distance < attackRange && canSeePlayer)
        {
            animator.SetBool("isAttacking", true);
            IsAggro = true;

        }

    }
}