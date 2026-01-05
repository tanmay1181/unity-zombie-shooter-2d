using UnityEngine;

public class Zombie : MonoBehaviour
{
    public float speed = 2f;

    float direction;          // +1 = right, -1 = left
    float minX, maxX;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Called by spawner
    public void Init(float dir, float levelMinX, float levelMaxX)
    {
        direction = dir;
        minX = levelMinX;
        maxX = levelMaxX;

        sr.flipX = direction < 0;
    }

    void Update()
    {
        // Move enemy
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        if (transform.position.x < minX - 1f ||
            transform.position.x > maxX + 1f)
        {
            //Destroy(gameObject);
        }
    }
}
