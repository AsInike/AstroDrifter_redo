using UnityEngine;

public class RealisticExplosion : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float duration = 0.8f;

    private ParticleSystem ps;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        if (ps == null)
        {
            Debug.LogError("RealisticExplosion needs Particle System!");
            Destroy(gameObject);
            return;
        }
        ps.Play();
        Destroy(gameObject, duration);
    }

    void Update()
    {
        transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 8f) * 0.3f);
    }
}