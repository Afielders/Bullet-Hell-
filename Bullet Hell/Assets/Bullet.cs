using UnityEngine;

public class Bullet : MonoBehaviour
{

    Rigidbody2D rb;
    Vector2 direction;
    public float speed = 8;
    public int damage = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Destroy bullet after X amount of seconds.
        Destroy(gameObject, 3);

        //Get the rigidbody component.
        rb = GetComponent<Rigidbody2D>();

        //Set the direction
        GameObject player = GameObject.Find("Player");
        direction = player.transform.position - transform.position;
        direction = direction.normalized;

        //Add a force to the bullet to make it move.
        rb.AddForce(direction * speed, ForceMode2D.Impulse);
    }

}
