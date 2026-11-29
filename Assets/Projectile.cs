using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float damage;
    private float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Remove projectile after 30 seconds
        Destroy(this.gameObject, 30f);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition = transform.position;
        transform.Translate(new Vector3(0, Time.deltaTime * speed, 0));
    }

    public void Init(float damage, float speed)
    {
        this.damage = damage;
        this.speed = speed;
    }
}
