using UnityEngine;

public class SpawnerRx : MonoBehaviour
{
    [SerializeField] private GameObject _obstaclePrefab;
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private float _spawnX = 10f;
    [SerializeField] private float _minY = -3f;
    [SerializeField] private float _maxY = 3f;

    private float _timer;

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > _spawnInterval)
        {
            _timer = 0f;
            SpawnObjects();
        }
    }

    private void SpawnObjects()
    {
        var obstacle = ObjectPoolRx.Instance.Get(_obstaclePrefab);
        obstacle.transform.position = new Vector3(_spawnX, Random.Range(_minY, _maxY), 0);

        var coin = ObjectPoolRx.Instance.Get(_coinPrefab);
        coin.transform.position = new Vector3(_spawnX, Random.Range(_minY, _maxY), 0);
    }
}