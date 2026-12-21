using UnityEngine;

public class BarrelSpawner : MonoBehaviour
{
    [SerializeField] GameObject _barrelPrefab;
    [SerializeField] float _spawnInterval = 3f;
    [SerializeField] float _pushForce = 6f;

    float _timer;

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _spawnInterval)
        {
            SpawnBarrel();
            _timer = 0f;
        }
    }

    void SpawnBarrel()
    {
        if (_barrelPrefab == null) return;

        GameObject barrel = Instantiate(_barrelPrefab, transform.position, transform.rotation);

        Rigidbody rb = barrel.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(transform.forward * _pushForce, ForceMode.Impulse);
        }
    }
}