using UnityEngine;
using UnityEngine.AI;

public class BossHealth : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 200f;
    private float _currentHealth;
    [SerializeField] private HealthBossBar _healthBar;
    private bool _isDead = false;

    void Start()
    {
        _currentHealth = _maxHealth;
        if (_healthBar != null)
        {
            _healthBar._maxValue = _maxHealth;
            _healthBar.UpdateBar(_currentHealth);
        }
    }

    public bool IsDead()
    {
        return _isDead;
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        _currentHealth -= damage;
        if (_currentHealth < 0f) _currentHealth = 0f;

        if (_healthBar != null)
        {
            _healthBar.UpdateBar(_currentHealth);
        }

        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDead) return;
        _isDead = true;

        RobotBoss bossAI = GetComponent<RobotBoss>();
        if (bossAI != null) bossAI.enabled = false;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        LevelController levelController = FindAnyObjectByType<LevelController>();
        if (levelController != null) levelController.BossDefeated();
            
        Destroy(gameObject, 2f);
    }
}