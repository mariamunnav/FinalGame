using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int _maxHealth = 5;
    [SerializeField] Slider _healthBar; // el Slider del Canvas del enemigo
    int _health;

    void Start()
    {
        _health = _maxHealth;
        UpdateBar();
    }

    public void TakeDamage(int amount = 1)
    {
        _health -= amount;
        UpdateBar();
        if (_health <= 0) Destroy(gameObject);
    }

    void UpdateBar()
    {
        if (_healthBar) _healthBar.value = (float)_health / _maxHealth;
    }
}