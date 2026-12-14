using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject _enemyPrefab;
    [SerializeField] Transform _spawnPoint;
    [SerializeField] float _spawnRate = 5f;
    [SerializeField] int _maxEnemies = 0;
    [SerializeField] bool _stopWhenPlayerLeaves = false; // false = una vez activado, sigue para siempre

    int _spawned;
    bool _activated;
    Coroutine _routine;

    // Ya no hay Start(): el portal espera al trigger

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !_activated)
        {
            _activated = true;
            _routine = StartCoroutine(SpawnRoutine());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (_stopWhenPlayerLeaves && other.CompareTag("Player") && _routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
            _activated = false; // podrá reactivarse al volver
        }
    }

    IEnumerator SpawnRoutine()
    {
        while (_maxEnemies == 0 || _spawned < _maxEnemies)
        {
            yield return new WaitForSeconds(_spawnRate);
            Transform point = _spawnPoint ? _spawnPoint : transform;
            Instantiate(_enemyPrefab, point.position, point.rotation);
            _spawned++;
        }
    }
}