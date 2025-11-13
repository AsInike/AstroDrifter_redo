using UnityEngine;

public class AsteroidCollision : MonoBehaviour
{
    [Header("Explosion Sound")]
    public AudioClip explosionSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        // DEBUG: Prove collision
        Debug.Log($"ASTEROID HIT BY: {other.name} | TAG: {other.tag}");

        if (other.CompareTag("Bullet"))
        {
            PlayDestroyProofSound();
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Player"))
        {
            PlayDestroyProofSound();
            Destroy(gameObject);
            return;
        }
    }

    void PlayDestroyProofSound()
    {
        if (explosionSound == null) return;

        GameObject soundObj = new GameObject("AsteroidExplosionSound");
        soundObj.transform.position = transform.position;
        
        AudioSource src = soundObj.AddComponent<AudioSource>();
        src.spatialBlend = 0f;
        src.volume = 0.9f;
        src.PlayOneShot(explosionSound);
        
        Destroy(soundObj, explosionSound.length + 0.1f);
    }
}