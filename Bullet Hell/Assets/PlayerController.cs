using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    //The direction the user wants to move in.
    private Vector2 direction = Vector2.zero;

    private Rigidbody2D rb;

    public float speed = 5;

    public int health = 10;

    private Color player_color;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Store the color of the player.
        player_color = GetComponent<SpriteRenderer>().color;
       
    }

    // Update is called once per frame
    void Update()
    {
        //Get the user provided input
        //Horizontal
        if(Input.GetKey(KeyCode.D))
        {
            direction.x = 1;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            direction.x = -1;
        }
        else
        { 
            direction.x = 0;
        }
      
        //Vertical
        if (Input.GetKey(KeyCode.W))
        {
            direction.y = 1;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            direction.y = -1;
        }
        else
        {
            direction.y = 0;
        }

        //Normalize the directuin so the player doesn't move quicker along the diaginals.
        direction = direction.normalized;
    }

    private void FixedUpdate()
    {
        //Move the player.
        rb.MovePosition(rb.position + (direction * speed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Make the player take damage.
        health -= collision.GetComponent<Bullet>().damage;

        //Turn the player red and then turn back to the player_color after a small time.
        GetComponent<SpriteRenderer>().color = Color.red;
        StartCoroutine(ColorNormal());

        //Destroy the game object that was collided with.
        Destroy(collision.gameObject);
    }

    IEnumerator ColorNormal()
    {
        //Wait 0.25 seconds.
        yield return new WaitForSeconds(0.25f);

        //Change back to the original color.
        GetComponent<SpriteRenderer>().color = player_color;
    }

    private void OnDrawGizmos()
    {
        //Draw the direction of the black line.
        Gizmos.color = Color.black;
        Gizmos.DrawLine(Vector3.zero, (Vector3)direction);
    }
}
