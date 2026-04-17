using UnityEngine;

public class PlayerControllerRx : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _upForce = 50f;
    [SerializeField] private float _gravity = -9.8f;
    private float _verticalVelocity;

    [Header("References")]
    [SerializeField] private PlayerHealthRx _playerHealth;
    [SerializeField] private GameManagerRx _gameManager;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space) || Input.touchCount > 0)
        {
            _verticalVelocity += _upForce * Time.deltaTime;
        }

        _verticalVelocity += _gravity * Time.deltaTime;
        transform.position += Vector3.up * _verticalVelocity * Time.deltaTime;

        if (transform.position.y < -5 || transform.position.y > 5)
        {
            _gameManager.RestartGame();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            _playerHealth.TakeDamage(20);
            collision.gameObject.SetActive(false);
        }
        else if (collision.CompareTag("Coin"))
        {
            _playerHealth.AddMedkit(1);
            _gameManager.AddScore(1);
            collision.gameObject.SetActive(false);
        }
    }
}