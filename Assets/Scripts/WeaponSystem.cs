using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 12f;
    public float fireRate = 0.22f;

    float lastShot = 0f;

    public void Fire(bool facingLeft)
    {
        if (Time.time - lastShot < fireRate) return;
        lastShot = Time.time;
        if (projectilePrefab == null || firePoint == null) return;
        var proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        var rb = proj.GetComponent<Rigidbody2D>();
        if (rb) rb.velocity = new Vector2((facingLeft ? -1 : 1) * projectileSpeed, 0);
    }
}
