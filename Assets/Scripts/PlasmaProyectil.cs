using UnityEngine;

public class PlasmaProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 35f;
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private int damage = 1; // Daño al jugador (si tu jugador tiene 3 vidas, deja 1)

    private Transform shooter;
    private bool hasHit = false;

    public void Initialize(Transform shooterTransform)
    {
        shooter = shooterTransform;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += transform.forward * (speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        // Ignora al propio jefe que disparó la bala
        if (shooter != null && other.transform.IsChildOf(shooter)) return;

        // Ignora otros proyectiles de plasma
        if (other.GetComponent<PlasmaProjectile>() != null) return;

        // Ignora triggers (como el GroundTrigger de los pies del jugador)
        if (other.isTrigger) return;

        // Si choca con el jugador, le quita vida y se destruye
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }

            hasHit = true;
            Destroy(gameObject);
            return;
        }

        // Si choca con paredes, suelo o cualquier otro objeto sólido, se destruye
        hasHit = true;
        Destroy(gameObject);
    }
}