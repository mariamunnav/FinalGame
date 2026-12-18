using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyNPCNavigator : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;
    private Animator _animator;
    [SerializeField] private PlayerInputController _player;

    [Header("Umbrales de Distancia (Práctica 2.3)")]
    [SerializeField] private float _detectionRadius = 10f;    // [umbral_detección]
    [SerializeField] private float _interactionRadius = 2.5f; // [umbral_interacción]

    [Header("Configuración de Grito y Huida")]
    [SerializeField] private float _screamDuration = 2.0f;    // Duración de la animación de gritar
    [SerializeField] private float _fleeDistance = 12.0f;     // Distancia a la que huye tras gritar

    private bool _isScreaming = false;
    private bool _hasScreamed = false;
    private bool _wasOnOffMeshLink = false; // Detecta el inicio exacto del salto en la NavMesh

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (_player == null)
            _player = FindAnyObjectByType<PlayerInputController>();

        _navMeshAgent.stoppingDistance = _interactionRadius * 0.9f;
    }

    void Update()
    {
        if (!_player) return;

        float distance = Vector3.Distance(transform.position, _player.transform.position);

        // Detección automática de salto y aire mediante la NavMesh
        bool isJumpingLink = _navMeshAgent.isOnOffMeshLink;
        bool isGrounded = !isJumpingLink;

        // Justo en el frame en el que empieza a cruzar un hueco/salto de la NavMesh:
        if (isJumpingLink && !_wasOnOffMeshLink && _animator != null)
        {
            _animator.SetTrigger("jump");
        }
        _wasOnOffMeshLink = isJumpingLink;

        // Actualizar parámetros del Animator
        if (_animator != null)
        {
            _animator.SetFloat("distance", distance);
            _animator.SetBool("hasScreamed", _hasScreamed);
            _animator.SetBool("isGrounded", isGrounded);
            _animator.SetBool("isScreaming", _isScreaming);
        }

        // 1. ESTADO WALK_AWAY: Huye hasta llegar al punto seguro
        if (_hasScreamed)
        {
            _navMeshAgent.isStopped = false;
            // Cuando ha calculado la ruta y llega a menos de 0.6m del destino de huida
            if (!_navMeshAgent.pathPending && _navMeshAgent.remainingDistance <= _navMeshAgent.stoppingDistance + 0.6f)
            {
                _hasScreamed = false;
                _navMeshAgent.isStopped = true;
                _navMeshAgent.ResetPath(); // Limpia la ruta para que no siga avanzando
            }
            return;
        }

        // 2. ESTADO INTERACT_PLAYER: Quieto gritando al jugador
        if (_isScreaming)
        {
            _navMeshAgent.isStopped = false;
            _navMeshAgent.stoppingDistance = 1.2f; // <-- Le deja seguir acercándose mientras grita
            _navMeshAgent.SetDestination(_player.transform.position);
            
            LookAtPlayerFlat();
            return;
        }

        // 3. DISTANCIAS DE DETECCIÓN E INTERACCIÓN
        if (distance <= _interactionRadius)
        {
            StartCoroutine(ScreamAndFleeRoutine());
        }
        else if (distance <= _detectionRadius)
        {
            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(_player.transform.position);
            LookAtPlayerFlat();
        }
        else
        {
            _navMeshAgent.isStopped = true;
        }
    }

    private IEnumerator ScreamAndFleeRoutine()
    {
        _isScreaming = true;
        _navMeshAgent.isStopped = true;

        yield return new WaitForSeconds(_screamDuration);

        _isScreaming = false;
        _hasScreamed = true;

        Vector3 dirAway = (transform.position - _player.transform.position).normalized;
        Vector3 targetFleePos = transform.position + dirAway * _fleeDistance;

        if (NavMesh.SamplePosition(targetFleePos, out NavMeshHit hit, _fleeDistance, NavMesh.AllAreas))
        {
            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(hit.position);
        }
        else
        {
            _hasScreamed = false;
        }
    }

    private void LookAtPlayerFlat()
    {
        Vector3 lookPos = new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z);
        transform.LookAt(lookPos);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _interactionRadius);
    }
}