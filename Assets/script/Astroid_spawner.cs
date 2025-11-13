using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Astroid_spawner : MonoBehaviour
{
    [Header("Asteroid")]
    public GameObject asteroidPrefab;
    public int asteroidCount = 20;
    public float minSize = 0.8f, maxSize = 2.2f;

    [Header("Movement")]
    public float speedMin = 2f;
    public float speedMax = 5f;
    public float spawnY_Min = -6f;
    public float spawnY_Max = 6f;

    [Header("Progressive Difficulty")]
    public float startDelay = 0.15f;      // Start easy (slow spawn)
    public float minDelay = 0.03f;        // Endgame FAST (0.03s between asteroids)
    public float delayReductionTime = 60f; // After 60s = MAX difficulty
    public float delayAfterWaveClear = 1.5f;

    private Camera cam;
    private List<GameObject> currentWave = new List<GameObject>();
    private float playTime = 0f;

    void Start()
    {
        cam = Camera.main;
        StartCoroutine(SpawnWaves());
    }

    void Update()
    {
        playTime += Time.deltaTime;  // Track play time
    }

    // 🔥 PROGRESSIVE DELAY: Starts 0.15s → Drops to 0.03s over 60s
    float GetCurrentDelay()
    {
        float progress = Mathf.Clamp01(playTime / delayReductionTime);
        return Mathf.Lerp(startDelay, minDelay, progress);
    }

    IEnumerator SpawnWaves()
    {
        while (true)
        {
            float currentDelay = GetCurrentDelay();
            yield return StartCoroutine(SpawnOneWave(currentDelay));
            yield return StartCoroutine(WaitUntilWaveGone());
            yield return new WaitForSeconds(delayAfterWaveClear);
        }
    }

    IEnumerator SpawnOneWave(float delayBetweenAsteroids)
    {
        currentWave.Clear();

        for (int i = 0; i < asteroidCount; i++)
        {
            GameObject ast = SpawnSingleAsteroid();
            currentWave.Add(ast);
            yield return new WaitForSeconds(delayBetweenAsteroids);
        }
    }

    GameObject SpawnSingleAsteroid()
    {
        float spawnY = Random.Range(spawnY_Min, spawnY_Max);
        Vector3 spawnPos = new Vector3(cam.ViewportToWorldPoint(Vector3.right).x + 2f, spawnY, 0f);

        Quaternion rot = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
        float size = Random.Range(minSize, maxSize);

        GameObject ast = Instantiate(asteroidPrefab, spawnPos, rot);
        ast.transform.localScale = Vector3.one * size;

        Rigidbody2D rb = ast.GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.gravityScale = 0f;
            // 🔥 SPEED INCREASES TOO!
            float currentSpeedMax = speedMax + (playTime / delayReductionTime) * 3f;
            float speed = Random.Range(speedMin, currentSpeedMax);
            rb.velocity = Vector2.left * speed;
            rb.angularVelocity = Random.Range(-150f, 150f);
        }

        StartCoroutine(RemoveWhenGone(ast));
        return ast;
    }

    IEnumerator RemoveWhenGone(GameObject ast)
    {
        while (ast != null && ast.transform.position.x > cam.ViewportToWorldPoint(Vector3.left).x - 10f)
        {
            yield return null;
        }
        if (ast != null) Destroy(ast);
        currentWave.Remove(ast);
    }

    IEnumerator WaitUntilWaveGone()
    {
        while (currentWave.Count > 0)
        {
            currentWave.RemoveAll(a => a == null);
            yield return new WaitForSeconds(0.2f);
        }
    }

    // DEBUG: Show current difficulty
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 30), $"Play Time: {playTime:F1}s");
        GUI.Label(new Rect(10, 40, 300, 30), $"Spawn Delay: {GetCurrentDelay():F3}s");
    }
}