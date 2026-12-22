using UnityEngine;

public class RocketMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float _speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] bool _fromPlayer; // márcalo solo en el prefab del jugador
    [SerializeField] float _lifeTime = 5f; // segundos hasta que el proyectil se autodestruye
    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        Destroy(gameObject, _lifeTime);
    }
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (_fromPlayer)
        {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage();
            Destroy(gameObject);
        }
        }
        else if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health != null) health.TakeDamage();
            Destroy(gameObject);
        }

    }
    


}
