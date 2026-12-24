using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3.5f;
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


        if (Input.GetKeyDown(KeyCode.Space) && Time.time > _laserfire)
        {
            FireLaser();
        }

    }

    void CalculateMovement()
    {
        // Horizontal and Vertical Movement is calculated 

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Calculate movement speed without modifying base speed.
        float currentSpeed = _speed;

        if (_isSpeedBoostActive)
        {
            currentSpeed = _speed * _speedMultiplier;
        }

        transform.Translate(Vector3.right * horizontalInput
            * currentSpeed * Time.deltaTime);

        transform.Translate(Vector3.up * verticalInput
            * currentSpeed * Time.deltaTime);


        // Horizontal Bounds 

        if (transform.position.y >= 0)
        {
            transform.position = new Vector3(transform.position.x, 0, 0);
        }
        else if (transform.position.y <= -3.8f)
        {
            transform.position = new Vector3(transform.position.x, -3.8f, 0);
        }

        // Vertical Bounds

        if (transform.position.x > 11.3f)
        {
            transform.position = new Vector3(-11.3f, transform.position.y, 0);
        }
        else if (transform.position.x <= -11.3f)
        {
            transform.position = new Vector3(11.3f, transform.position.y, 0);
        }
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