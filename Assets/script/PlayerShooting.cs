using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerShooting : MonoBehaviour
{
    [Header("Bullet")]
    public GameObject bulletPrefab;  
    public Transform firePoint;

    [Header("Fire Rate")]
    public float fireRate = 0.2f;

    [Header("Bullet Speed")]
    public float bulletSpeed = 10f;

    [Header("SHOOT SOUND")]
    public AudioClip shootClip;

    [Header("Pooling")]
    public int poolSize = 50;

    private Queue<GameObject> bulletPool = new Queue<GameObject>();
    private AudioSource audioSource;
    private float nextFireTime = 0f;
    private bool poolReady = false;

    void Start()
    {
        // SAFE PREFAB CHECK
        if (bulletPrefab == null)
        {
            Debug.LogError("PlayerShooting: Drag BULLET PREFAB from PROJECT!");
            enabled = false;
            return;
        }

        // Auto AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        // CREATE POOL (NO RUNTIME Instantiate!)
        StartCoroutine(CreateBulletPool());
    }

    IEnumerator CreateBulletPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);  // Inactive in pool
            bulletPool.Enqueue(bullet);
        }
        poolReady = true;
        Debug.Log($"PlayerShooting: Pool ready with {poolSize} bullets!");
        yield return null;
    }

    void Update()
    {
        if (!poolReady || Time.time < nextFireTime) return;

        Shoot();
        nextFireTime = Time.time + fireRate;
    }

    void Shoot()
    {
        if (bulletPool.Count == 0) return;

        GameObject bullet = bulletPool.Dequeue();
        bullet.SetActive(true);
        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = firePoint.right * bulletSpeed;
            rb.gravityScale = 0f;
        }

        StartCoroutine(ReturnToPool(bullet, 2f));

        if (shootClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootClip);
        }
    }

    IEnumerator ReturnToPool(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bullet != null)
        {
            bullet.SetActive(false);
            bulletPool.Enqueue(bullet);
        }
    }
}