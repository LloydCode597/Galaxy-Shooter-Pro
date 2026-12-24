
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField]
    private float _rotationSpeed = 3.0f;

    [SerializeField]
    private GameObject _explosionPrefab;

    private SpawnManager _spawnManager;
    private Collider2D _asteroidCollider;

    private bool _isDestroyed = false;

    private void Awake()
    {
        _asteroidCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        _spawnManager = FindAnyObjectByType<SpawnManager>();
    }

    private void Update()
    {
        if (_isDestroyed)
        {
            return;
        }

        transform.Rotate(
            Vector3.forward *
            _rotationSpeed *
            Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDestroyed ||
            other == null ||
            !other.enabled ||
            !other.CompareTag("Laser"))
        {
            return;
        }

        if (_spawnManager == null)
        {
            Debug.LogError("Spawn Manager is missing.");
            return;
        }

        _isDestroyed = true;

        if (_asteroidCollider != null)
        {
            _asteroidCollider.enabled = false;
        }

        other.enabled = false;
        Destroy(other.gameObject);

        if (_explosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                _explosionPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(explosion, 2.8f);
        }

        _spawnManager.StartSpawning();

        Destroy(gameObject, 0.2f);
    }
}
