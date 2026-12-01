using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float speed = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX=speed;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        FlipHorizontalMovement();
    }
    void FlipHorizontalMovement()
    {
        speed=-speed;
        transform.localScale=new Vector2(transform.localScale.x,transform.localScale.y);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("End Point"))
        {
            FlipHorizontalMovement();
        }
    }
}
