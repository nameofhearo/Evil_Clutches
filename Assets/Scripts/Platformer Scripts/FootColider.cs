using Unity.VisualScripting;
using UnityEngine;

public class FootColider : MonoBehaviour
{
    public float jumpForce = 10f;
    public float springForce = 100f;
    private Rigidbody2D player;
    void Start()
    {
        player = GetComponentInParent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy") && player.linearVelocity.y < 0)
        {
           
            if(collision.GetComponent<EnemyPatrol>())
            {
                player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
                collision.GetComponent<EnemyPatrol>().GotHit();
            }
        }
        if(collision.gameObject.CompareTag("Spring") && player.linearVelocity.y < 0)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, springForce);
        }
    }
    
    void Update()
    {
        
    }
}
