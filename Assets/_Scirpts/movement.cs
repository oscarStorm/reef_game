using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float speed = 4;

    private Rigidbody2D rb;
    private Vector2 move;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        move = Vector2.zero;

        if (Input.GetKey(KeyCode.UpArrow)) move.y += 1;
        if (Input.GetKey(KeyCode.DownArrow)) move.y -= 1;
        if (Input.GetKey(KeyCode.LeftArrow)) move.x -= 1;
        if (Input.GetKey(KeyCode.RightArrow)) move.x += 1;

        move = move.normalized * speed;
    }

    void FixedUpdate()
    {
        Vector2 targetVelocity = move;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, 0.5f);
    }
}