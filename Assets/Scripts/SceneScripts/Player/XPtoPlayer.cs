using UnityEngine;

public class XPtoPlayer : MonoBehaviour
{
    
    public bool isFollowing = false;
    public Transform playerTransform;
    private Rigidbody2D rb;
    public float VelocidadeXP = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isFollowing || playerTransform == null) return;

        Vector2 direction = (playerTransform.position - transform.position).normalized;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        rb.linearVelocity = direction * VelocidadeXP;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isFollowing = true;
            playerTransform = collision.transform;
        }
    }
}
