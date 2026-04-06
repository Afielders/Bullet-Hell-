using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    //The direction the user wants to move in.
    private Vector2 direction = Vector2.zero;

    private Rigidbody2D rb;

    public float speed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

       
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
        //Destroy the game object that was collided with.
        Destroy(collision.gameObject);
    }

    private void OnDrawGizmos()
    {
        //Draw the direction of the black line.
        Gizmos.color = Color.black;
        Gizmos.DrawLine(Vector3.zero, (Vector3)direction);
    }
}
