using Unity.VisualScripting;
using UnityEngine;

public class CrumbleBlock : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator;
    private BoxCollider2D bc;

    public GameObject breakSound;


    //both fixPoint and isBroken switches are handeled by the unity animations for CrumbleBlock
    public bool isBroken = false;
    public bool fixPoint = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        animator.Play("CrumbleBlockBreak");
        if(collision.gameObject.CompareTag("Player"))
        {
            GameObject temp = Instantiate(breakSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
           
        }

    }

    

    // Update is called once per frame
    void Update()
    {
        if (isBroken)
        { 
            bc.enabled = false;
            sprite.enabled = false;
        }
        if (fixPoint)
        { 
            bc.enabled = true;
            sprite.enabled =true;
            animator.Play("CrumbleBlock");
            fixPoint = false;
        }

        if (bc.enabled == false) animator.Play("Broken");

    }
}
