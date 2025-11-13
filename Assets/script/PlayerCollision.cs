using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    [Header("Game Over")]
    public string homeSceneName = "HomeScene";
    public float deathDelay = 1.2f;

    [Header("Effects")]
    public GameObject explosionPrefab;
    public AudioClip explosionSound;

    private static GameObject sceneLoader;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"PLAYER HIT: {other.name} | TAG: {other.tag}");

        if (other.CompareTag("Asteroid"))
        {
            Debug.Log("PLAYER DESTROYED!");

            SpawnPlayerExplosion();
            PlayPlayerExplosionSound();

            // CREATE PERSISTENT LOADER (survives destroy!)
            CreateSceneLoader(homeSceneName, deathDelay);

            Destroy(gameObject);
        }
    }

    void CreateSceneLoader(string sceneName, float delay)
    {
        // Persistent loader object
        if (sceneLoader == null)
        {
            sceneLoader = new GameObject("SceneLoader");
            DontDestroyOnLoad(sceneLoader);
            sceneLoader.AddComponent<SceneLoaderHelper>().LoadScene(sceneName, delay);
        }
    }

    void SpawnPlayerExplosion()
    {
        if (explosionPrefab != null)
        {
            GameObject exp = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            exp.transform.localScale = Vector3.one * 1.8f;
        }
    }

    void PlayPlayerExplosionSound()
    {
        if (explosionSound != null)
        {
            GameObject soundObj = new GameObject("PlayerExplosionSound");
            soundObj.transform.position = transform.position;
            AudioSource src = soundObj.AddComponent<AudioSource>();
            src.spatialBlend = 0f;
            src.volume = 1.3f;
            src.PlayOneShot(explosionSound);
            Destroy(soundObj, explosionSound.length + 0.1f);
        }
    }
}

// AUTO-CREATED HELPER (handles delayed load)
public class SceneLoaderHelper : MonoBehaviour
{
    public void LoadScene(string sceneName, float delay)
    {
        StartCoroutine(DelayedLoad(sceneName, delay));
    }

    IEnumerator DelayedLoad(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
        Destroy(gameObject);
    }
}