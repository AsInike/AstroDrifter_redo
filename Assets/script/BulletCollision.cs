using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    [Header("Explosion")]
    public GameObject explosionPrefab;  // Drag Explosion Prefab

    void OnTriggerEnter2D(Collider2D other)
    {
        // Hit Asteroid?
        if (other.CompareTag("Asteroid"))
        {
            // SPAWN EXPLOSION
            SpawnExplosion();
            
            // DESTROY BOTH
            Destroy(other.gameObject);  // Asteroid
            Destroy(gameObject);        // Bullet
        }
    }

    void SpawnExplosion()
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 0.5f);  // Auto-cleanup
        }
    }
}