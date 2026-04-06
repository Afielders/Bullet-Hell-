using UnityEngine;


public class BulletSpawner : MonoBehaviour
{
    public Camera cam;
    public GameObject bullet;
    private float spawn_timer = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Count down the timer so it can spawn a bullet.
        spawn_timer -= Time.deltaTime;
        if(spawn_timer <= 0)
        {
            spawn_timer = 1;
            SpawnBullet();
        }
    }
    private void SpawnBullet()
    {
        GameObject new_bullet = Instantiate(bullet);
        int x_pos = 0;
        int y_pos = 0;

        //50% chance to spawn the bullet at the sides or top/bottom of the screen.
        if (Random.value < 0.5f)
        {
            //Spawn left side.
            if (Random.value < 0.5f)
            {
                x_pos = 0;
            }
            else //Spawn right side.
            {
                x_pos = cam.scaledPixelWidth;
            }
            //Pick a random y value to spawn at.
            y_pos = Random.Range(0, cam.scaledPixelHeight);
        }
        else
        {
            //Spawn bottom
            if (Random.value < 0.5f)
            {
                if (Random.value < 0.5f)
                {
                    y_pos = 0;
                }
                else //Spawn top.
                {
                    y_pos = cam.scaledPixelHeight;
                }
                //Pick a random x value to spawn at.
                x_pos = Random.Range(0, cam.scaledPixelWidth);
            }
        }

        //Convert x/y pos to world space
        Vector3 spawn_point = new Vector3(x_pos, y_pos, 0);
        spawn_point = cam.ScreenToWorldPoint(spawn_point);
        spawn_point.z = 0;

        //Position the bullet
        new_bullet.transform.position = spawn_point;
    }
}
