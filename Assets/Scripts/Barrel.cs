using UnityEngine;

public class Barrel : MonoBehaviour
{
    [SerializeField] int _damage = 1;
    [SerializeField] float _lifeTime = 8f;
    [SerializeField] float _rollSpeed = 6f;     // Velocidad de giro (radianes/s)
    [SerializeField] float _initialPush = 4f;   // Empujón inicial para que arranque

    Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Destroy(gameObject, _lifeTime);

        if (_rb != null)
        {
            // Empujón suave inicial hacia delante
            _rb.AddForce(transform.forward * _initialPush, ForceMode.VelocityChange);
        }
    }

    void FixedUpdate()
    {
        if (_rb != null)
        {
            // Aplica giro continuo alrededor del eje X (ajusta el signo - o + según hacia dónde ruede)
            _rb.AddTorque(transform.right * _rollSpeed, ForceMode.Force);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
       if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = collision.gameObject.GetComponentInParent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(_damage);
                Debug.Log("¡Barril golpeó al jugador! -" + _damage + " vida");
            }
            else
            {
                Debug.LogWarning("El objeto con tag 'Player' no tiene PlayerHealth.");
            }

            Destroy(gameObject);
        }
    }
}