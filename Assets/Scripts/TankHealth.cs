using UnityEngine;

public class TankHealth : MonoBehaviour
{
    [Header("Vida del tanque")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("Opcional al morir")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float destroyDelay = 0f;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        Debug.Log($"{gameObject.name} recibió {damage} de daño. Vida: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        IsDead = true;
        Debug.Log($"{gameObject.name} destruido");

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject, destroyDelay);
    }

    [ContextMenu("Probar daño (-25)")]
    private void TestDamage()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Pulsa Play primero para probar el daño.");
            return;
        }
        TakeDamage(25);
    }
}