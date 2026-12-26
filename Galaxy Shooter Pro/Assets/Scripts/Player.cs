using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3.5f;

    [SerializeField, Min(0f)]
    private float _horizontalPadding = 1f;

    private float _speedMultiplier = 2;
    [SerializeField]
    private GameObject _laserPrefab;
    [SerializeField]
    private float _fireRate = 0.5f;
    private float _laserfire = -1f;
    [SerializeField]
    private int __lives = 3;
    private SpawnManager _spawnManager;

    [SerializeField]
    private bool _isTripleShotActive = false;

    [SerializeField]
    private bool _isSpeedBoostActive = false;

    [SerializeField]
    private bool _isShieldActive = false;

    private Coroutine _tripleShotCoroutine;
    private Coroutine _speedBoostCoroutine;

    [SerializeField]
    private float _powerupDuration = 5.0f;

    [SerializeField]
    private GameObject _shieldVisualizer;

    [SerializeField]
    private GameObject _leftEngine, _rightEngine;

    [SerializeField]
    private int _score;

    private UIManager _uiManager;

    [SerializeField]
    private AudioClip _laserClip;
    [SerializeField]
    private AudioSource _audioSource;

    // Start is called before the first frame update
    void Start()
    {
        // take the current position = new position (0, 0, 0)
        transform.position = new Vector3(0, -3, 0);
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();

        if (_spawnManager == null)
        {
            Debug.LogWarning("The spawn manager is null");
        }

        if (_uiManager == null)
        {
            Debug.LogError("The uiManager is null");
        }

        if (_audioSource == null)
        {
            Debug.LogError("AudioSource is null");
        }
        else
        {
            _audioSource.clip = _laserClip;
        }
    }

    // Update is called once per frame
    void Update()
    {
        CalculateMovement();


        if (Input.GetKey(KeyCode.Space) && Time.time >= _laserfire)
        {
            FireLaser();
        }

    }


    private void CalculateMovement()
    {
        if (!PlayAreaBounds.TryGetBounds(out Rect bounds))
        {
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Preserve the corrected speed boost logic.
        float currentSpeed = _isSpeedBoostActive
            ? _speed * _speedMultiplier
            : _speed;

        Vector3 direction = new Vector3(
            horizontalInput,
            verticalInput,
            0f
        );

        direction = Vector3.ClampMagnitude(direction, 1f);

        transform.Translate(direction * currentSpeed * Time.deltaTime);

        Vector3 position = transform.position;

        // Calculate horizontal boundaries.
        float padding = Mathf.Min(
            _horizontalPadding,
            bounds.width * 0.25f
        );

        float leftBoundary = bounds.xMin + padding;
        float rightBoundary = bounds.xMax - padding;

        // Preserve horizontal screen wrapping.
        position.x = Mathf.Clamp(
        position.x,
        leftBoundary,
        rightBoundary
);

        // Preserve the original lower-screen movement area.
        float bottomBoundary = Mathf.Lerp(
            bounds.yMin,
            bounds.yMax,
            0.22f
        );

        float topBoundary = bounds.center.y;

        position.y = Mathf.Clamp(
            position.y,
            bottomBoundary,
            topBoundary
        );

        transform.position = position;
    }

    void FireLaser()
    {

        _laserfire = Time.time + _fireRate;

        if (_isTripleShotActive == true)
        {
            Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.05f, 0), Quaternion.identity);
            Instantiate(_laserPrefab, transform.position + new Vector3(-0.78f, -0.25f, 0), Quaternion.identity);
            Instantiate(_laserPrefab, transform.position + new Vector3(0.78f, -0.25f, 0), Quaternion.identity);
        }

        //else fire 1 laser
        else
        {
            Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.05f, 0), Quaternion.identity);
        }
        _audioSource.Play();
    }

    public void Damage()
    {

        if (__lives <= 0)
        {
            return;
        }

        if (_isShieldActive == true)
        {
            _isShieldActive = false;
            _shieldVisualizer.SetActive(false);
            return;
        }

        // Subtract a live by one
        __lives--;

        if (__lives == 2)
        {
            _leftEngine.SetActive(true);
        }
        else if (__lives == 1)
        {
            _rightEngine.SetActive(true);
        }

        _uiManager.UpdateLives(__lives);

        if (__lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            Destroy(this.gameObject);
        }
    }


    public void TripleShotActive()
    {
        _isTripleShotActive = true;

        // Cancel the previous timer if one exists.
        if (_tripleShotCoroutine != null)
        {
            StopCoroutine(_tripleShotCoroutine);
        }

        // Start a fresh power-up timer.
        _tripleShotCoroutine =
            StartCoroutine(TripleShotPowerDownRoutine());
    }

    IEnumerator TripleShotPowerDownRoutine()
    {
        yield return new WaitForSeconds(_powerupDuration);

        _isTripleShotActive = false;
        _tripleShotCoroutine = null;
    }

    public void SpeedBoostActive()
    {
        _isSpeedBoostActive = true;

        // Cancel the previous timer if one exists.
        if (_speedBoostCoroutine != null)
        {
            StopCoroutine(_speedBoostCoroutine);
        }

        // Start a fresh power-up timer.
        _speedBoostCoroutine =
            StartCoroutine(SpeedBoostPowerDownRoutine());
    }

    IEnumerator SpeedBoostPowerDownRoutine()
    {
        yield return new WaitForSeconds(_powerupDuration);

        _isSpeedBoostActive = false;
        _speedBoostCoroutine = null;
    }


    public void ShieldActive()
    {
        _isShieldActive = true;
        _shieldVisualizer.SetActive(true);
    }


    public void AddScore(int points)
    {
        if (__lives <= 0)
        {
            return;
        }

        _score += points;
        _uiManager.UpdateScore(_score);
    }

}