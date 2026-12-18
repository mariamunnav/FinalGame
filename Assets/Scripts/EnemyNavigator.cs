using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyNavigator : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;
    [SerializeField]private PlayerInputController _player;
    [SerializeField] private GameObject  _rocketPrefab; 
    [SerializeField] Transform _rocketSpawnPoint;
    [SerializeField]float _fireRate,_detectionRadius = 10f;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>(); //por convención, se pone el guión
        //bajo es una variable de un atributo de la clase
    }
   void Start()
    {
        _player = FindAnyObjectByType<PlayerInputController>();//para seguir
        //al jugador tengo que traerlo primero. Nos podemos traer a cualquier jugador
        //a partir de cualquier script que esté asignado. Cuidado porque el script loo 
        //pueden tener varios objetos, intentar elegir scripts que estén asociados a 
        //un único objetos(los identifique unívocamente)
        //ahora tengo una referencia al player directamente, la cual vamos a asociar
        //  al agente enemigo
        Debug.Log("Player encontrado: " + _player);
        if (_player) _navMeshAgent.SetDestination(_player.transform.position);
        //Puede ser que en algún momento del juego no exista player, así que nos tenemos
        //que asegurar de que no hay errores.
        //le paso el destino de player (con transform.position) como dirección a seguir
        //al agente con SetDestination
        //El agente parará según la configuración que tenga en el NevMeshAgent en Stopping 
        //Distance
        StartCoroutine(FireRoutine()); // Esto para más tarde
    }

    // Update is called once per frame
    void Update()
    {
        //if (_player) _navMeshAgent.SetDestination(_player.transform.position);
        //this.transform.LookAt(_player.transform.position);
        //importante actualizar siempre el lugar al que mira el agente,


        if (!_player) return;

        float distance = Vector3.Distance(transform.position, _player.transform.position);

        if (distance <= _detectionRadius)
        {
            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(_player.transform.position);
            transform.LookAt(_player.transform.position);
        }
        else
        {
            _navMeshAgent.isStopped = true; // se queda quieto fuera del radio
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger!!");
        Debug.Log("Enemigo tocado por: " + other.name + " | tag: " + other.tag);
        if (other.CompareTag("Player"))
        {
            //Destroy(this.gameObject); // para borrar elementos de la escena
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health != null) health.TakeDamage();
            Destroy(this.gameObject);
        }
    }
    IEnumerator FireRoutine() //Unity entiende que no es una rutina normal (cuando pongo IEnumerator)
    {
        while(_player)
        {
            //yield return hace que espere hasta que le devuelva algo (pausa el método de ejecución hasta que el método termina)
            yield return new WaitForSeconds(_fireRate); // Pausar esta corutina durante unos segundos
            //si lo pasara sin haber hecho una StartCoroutine pausaría todo el juego(todos los updates). 
            if (Vector3.Distance(transform.position, _player.transform.position) > _detectionRadius) continue;
            RocketMover newProjectile = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, this.transform.rotation).GetComponent<RocketMover>();
            //Instanciamos el proyectil, nos devuelve una referencia al Rocket que acabamos de crear del tipo RocketMover
            newProjectile.transform.LookAt(new Vector3(_player.transform.position.x, this.transform.position.y, _player.transform.position.z));
            //pasamos las coordenadas x y z (las horizontales) del jugador pero la y del enemigo, esto se hace para que el enemigo no se incline al 
            //disparar. 
        }
        
    }

    void OnDestroy()
    {
        Debug.Log("Enemigo destruido: " + gameObject.name);
    }
}
