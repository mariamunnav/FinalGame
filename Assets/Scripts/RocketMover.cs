using Unity.VisualScripting;
using UnityEngine;

public class RocketMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float speed=15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool _fromPlayer=true; //Como es el del jugador se le asigna true
    [SerializeField] float _lifeTime = 5f; // segundos hasta que el proyectil se autodestruye
    [SerializeField] private int damage=25; //Al soldado le va haciendo daño 25% cada plasma
    [SerializeField] private int _damageToPlayer=1; // daño al jugador si no es _fromPlayer
    private bool _hasHit=false;

    
    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        Destroy(gameObject, _lifeTime);
    }
    

    void Start()
    {
       _rigidbody.linearVelocity=transform.forward*speed;
    }

    void OnTriggerEnter(Collider other)
    {
        if(_hasHit) return;

        // Ignora otros triggers (como el GroundTrigger de los pies del Player)
        if(other.isTrigger) return; 
        //Ignora al NPC White Man
        if(other.CompareTag("NPC")) return;

        if (_fromPlayer)
        {
            if (other.CompareTag("Enemy"))
            {
                SoldierHealth soldier = other.GetComponentInParent<SoldierHealth>();
                if (soldier != null)
                {
                    soldier.TakeDamage(damage);
                    _hasHit=true;
                    Destroy(gameObject);
                } 
                CanvaHealthTank tank = other.GetComponentInParent<CanvaHealthTank>();
                if (tank != null)
                {
                    tank.TakeDamage(damage); // Si el método en CanvaHealthTank se llama distinto, usa ese nombre
                    _hasHit = true;
                    Destroy(gameObject);
                    return;
                }
                BossHealth boss = other.GetComponentInParent<BossHealth>();
                if (boss != null)
                {
                    boss.TakeDamage(damage);
                    _hasHit = true;
                    Destroy(gameObject);
                    return;
                }
            }
            _hasHit = true;
            Destroy(gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(_damageToPlayer);
                _hasHit=true;
                Destroy(gameObject);
                
            } 
        }
    }
}
