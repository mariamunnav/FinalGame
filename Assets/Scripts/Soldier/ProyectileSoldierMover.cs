using UnityEngine;

public class ProyectileSoldierMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float _speed=15f;
    [SerializeField] private float _lifeTime=5f;
    [SerializeField] private int _damage=25;
    [SerializeField] private int _damageToPlayer=1; //Daño al jugador (parte de 3 vidas)
    public bool _isPlayerProjectile=false;
    private bool _hasHit=false;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        //Si el proyectil no choca con nada y pasa unos segundos->(_lifeTime)
        //se destruya 
        Destroy(this.gameObject,_lifeTime);
    }
    void OnTriggerEnter(Collider other)
    {   
        if(_hasHit) return;
        //Ignora otros triggers (como el GroundTrigger de los pies del Player)
        if(other.isTrigger) return;
        // Ignora al White Man (NPC)
        if(other.CompareTag("NPC")) return;

        //Si el proyectil lo lanza el jugador, no se da a él y hace daño 
        //al enemigo
        if (_isPlayerProjectile)
        {
            if (other.CompareTag("Player")) return;

            SoldierHealth enemy=other.GetComponent<SoldierHealth>();
            if (enemy!=null)
            {
                enemy.TakeDamage(_damage);
                _hasHit=true;
                Destroy(this.gameObject);
            }
        }

        //Si el proyectil lo lanza un enemigo, ignora a los enemigos y hace
        //daño al jugador
        else
        {
            if(other.CompareTag("Enemy")) return;

            PlayerHealth player=other.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(_damageToPlayer);
            }

            _hasHit=true;
            Destroy(this.gameObject);
        }
    }
}

