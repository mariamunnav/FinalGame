using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TankProyectile : MonoBehaviour
{
    [Header("Ajustes del proyectil")]
    [SerializeField] private float speed = 22f;
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private int damage = 15;

    [Header("Opcional")]
    [SerializeField] private GameObject impactEffectPrefab;

    private Rigidbody rb;
    private GameObject owner;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(GameObject ownerObject, Vector3 direction)
    {
        owner = ownerObject;
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.linearVelocity = direction.normalized * speed;
    }

    private void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();

        // Por si pruebas la bala suelta en la escena sin el tanque
        if (rb.linearVelocity.sqrMagnitude < 0.01f)
        {
            rb.linearVelocity = transform.forward * speed;
        }

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignorar zonas trigger y al propio tanque que disparó
        if (other.isTrigger) return;
        if (owner != null && (other.gameObject == owner || other.transform.IsChildOf(owner.transform)))
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
           PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"Impacto al jugador (-{damage} vida)");
            }
        }

        if (impactEffectPrefab != null)
        {
            Instantiate(impactEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}