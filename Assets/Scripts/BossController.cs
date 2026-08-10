using UnityEngine;

public class BossController : MonoBehaviour
{
    public int maxHP = 100;
    int hp;
    public float moveSpeed = 2f;
    public Transform[] patrolPoints;
    int current = 0;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootInterval = 2f;
    float lastShoot = 0f;

    void Start()
    {
        hp = maxHP;
    }

    void Update()
    {
        if (patrolPoints.Length > 0)
        {
            Transform target = patrolPoints[current];
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, target.position) < 0.05f) current = (current + 1) % patrolPoints.Length;
        }

        if (Time.time - lastShoot > shootInterval)
        {
            lastShoot = Time.time;
            if (projectilePrefab && firePoint) Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        }
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0) Die();
    }

    void Die()
    {
        // placeholder death
        Destroy(gameObject);
    }
}
