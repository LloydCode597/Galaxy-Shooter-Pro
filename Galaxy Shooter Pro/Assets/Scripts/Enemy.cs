
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float _speed = 4.0f;

    [SerializeField]
    private float _destroyDelay = 2.8f;



    private Player _player;
    private Animator _animator;
    private AudioSource _audioSource;
    private Collider2D _enemyCollider;

    private bool _isDead = false;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        _enemyCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        _player = FindAnyObjectByType<Player>();
    }


    private void Update()
    {
        if (_isDead)
        {
            return;
        }

        transform.Translate(
            Vector3.down * _speed * Time.deltaTime
        );

        if (PlayAreaBounds.TryGetBounds(out Rect bounds))
        {
            float despawnY = bounds.yMin -
                PlayAreaBounds.OffscreenMargin;

            if (transform.position.y < despawnY)
            {
                Destroy(gameObject);
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore collisions after death.
        if (_isDead || other == null || !other.enabled)
        {
            return;
        }

        // Collision with the player.
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();

            if (player != null)
            {
                Die();
                player.Damage();
            }
        }

        // Collision with a laser.
        else if (other.CompareTag("Laser"))
        {
            Die();

            other.enabled = false;
            Destroy(other.gameObject);

            if (_player != null)
            {
                _player.AddScore(10);
            }
        }
    }

    private void Die()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;

        // Prevent further collisions immediately.
        if (_enemyCollider != null)
        {
            _enemyCollider.enabled = false;
        }

        // Play the destruction animation.
        if (_animator != null)
        {
            _animator.SetTrigger("OnEnemyDeath");
        }

        // Play the explosion sound once.
        if (_audioSource != null)
        {
            _audioSource.Play();
        }

        Destroy(gameObject, _destroyDelay);
    }
}
