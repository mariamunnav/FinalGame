using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;

public class SoldierNavigator : MonoBehaviour
{
    //Movimiento para la NavMesh
    //Esto era como el GPS del enemigo
    private NavMeshAgent _navMeshAgent;
    //Para cambiar de animaciones
    private Animator _animator;
    //Aquí toma referencia del jugador para perseguirlo
    private PlayerInputController _player;
    //Para controlar la salud del enemigo
    private SoldierHealth _soldierHealth;
   
    //Voy a poner q dispare cada x seg
    [SerializeField] private float _fireRate = 1f;
    //Indico que bala dispara y desde donde
    [SerializeField] private GameObject _rocketPrefab;
    [SerializeField] private Transform _rocketSpawnPoint;
   
    //Esto es para evitar que los enemigos te disparen desde el primer momento
    //Lo que hace es poner un rango de detección de distancia 25 (m)
    [SerializeField] private float _detectionRange = 25f;
    //Para que a partir de esa distancia el enemigo interactue
    //con el jugador 
    [SerializeField] private float _interactionRange=10f;

    //Asigno una distancia de huida para que tenga un destino 
    //para alejarse del jugador cuando esté crítico de vida
    [SerializeField] private float _huidaDistance=12f;
    //Para cuando empieza a huir no te siga apuntando, tenga UN solo punto de ida
    private bool _isRunningAway=false;
    //Para que siga huyendo a un punto de huida destino y no dispare mientras
    private bool _isFleeing = false;

    //Defino variables de tamaño y tiempo de salto
    [SerializeField] private float _jumpHeight=2f;
    [SerializeField] private float _jumpDuration=0.6f;
    private bool _isJumping=false;


    void Awake()
    {
        _navMeshAgent=GetComponent<NavMeshAgent>();
        _animator=GetComponent<Animator>();
        _soldierHealth=GetComponent<SoldierHealth>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Busca al jugador en la escena
        _player = FindAnyObjectByType<PlayerInputController>();

        //Eso es para evitar el deslizamiento cutre del enemigo en un NavMeshLink,
        //sirve para quitarle ese piloto automático
        if (_navMeshAgent != null)
        {
            //El enemigo no cruza solo, se queda esperando a que el código 
            //tome el control
            //Se dispara JumpAcrossLink(), que es la que hace todo el trabajo visual
            _navMeshAgent.autoTraverseOffMeshLink=false;
        }

        if (_animator != null)
        {
            _animator.SetBool("isGrounded",true);
        }

        //Ahora no comienza a disparar seguido y a perseguir al jugador, si no en idle
        //if (_player) _navMeshAgent.SetDestination(_player.transform.position);
        StartCoroutine(FireRoutine()); 
    }

    // Seguridad extra: si el script se desactiva por cualquier motivo, para todas las corrutinas
    void OnDisable()
    {
        StopAllCoroutines();
    }

    //Para que dispare seguidamente
    IEnumerator FireRoutine()
    {   
        // Mientras exista el jugador y el soldado siga vivo
        while (_player && (_soldierHealth == null || !_soldierHealth.IsDead()))
        {
            //Primero espera 2 seg, para que no comience la partida disparando
            yield return new WaitForSeconds(_fireRate);

            // Si murió durante la espera, corta el bucle y no dispara
            if (_soldierHealth != null && _soldierHealth.IsDead()) yield break;

            //Esto es para saber si tiene que disparar o no 
            //Cuando no haya jugador, esté huyendo o saltando, no dispara
            if(!_player || _isFleeing || _isJumping) continue;
            
            //Distancia entre soldado enemigo y jugador
            float dist=Vector3.Distance(transform.position, _player.transform.position);

            // Solo dispara si el jugador está dentro del rango de ataque, si tiene un 
            // proyectil asignado y su posición de salida
            if (dist<=_interactionRange && _rocketPrefab!=null && _rocketSpawnPoint!=null)
            {   
                GameObject projObj = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, transform.rotation);
                ProyectileSoldierMover newProjectile = projObj.GetComponent<ProyectileSoldierMover>();
                if (newProjectile != null)
                {
                    newProjectile._isPlayerProjectile = false; // Marca la bala como enemiga para que no dañe a otros enemigos
                    newProjectile.transform.LookAt(new Vector3(_player.transform.position.x, _rocketSpawnPoint.position.y, _player.transform.position.z));
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {   

        //Si no hay jugador, no hay NavMesh o el soldado está muerto, no se mueve
        if (!_player || _navMeshAgent == null || (_soldierHealth != null && _soldierHealth.IsDead())) return;

        //Si llega a un objeto con NavMeshLink, pasa de jump -> in_air -> land
        if (_navMeshAgent.isOnOffMeshLink && !_isJumping)
        {
            StartCoroutine(JumpAcrossLink());
            return;
        }
        
        if(_isJumping) return;

        //Compruebo si el enemigo está crítico de vida y tiene que huir
        if(_soldierHealth!=null && _soldierHealth.IsLowHealth())
        {
            //Si no está huyendo, lo pongo en true y calcula la ruta de huida
            if (!_isRunningAway)
            {
                _isRunningAway = true;
                _isFleeing = true;
                // Calcula la ruta de huida del enemigo UNA sola vez (no por frame),
                //en sentido contrario del jugador
                //.normalized es para calcular vector unitario
                Vector3 fleeDir = (transform.position - _player.transform.position).normalized;
                //Calcula punto exacto de destino de huida
                Vector3 fleeTarget = transform.position + fleeDir * _huidaDistance;
                //Comprueba que la navMesh no esté bloqueada y que el enemigo pueda moverse
                _navMeshAgent.isStopped = false;
                //Para evitar obstáculos en la ruta de huida
                _navMeshAgent.SetDestination(fleeTarget);
            }

            // Comprueba si ya ha llegado al punto de huida
            bool hasArrived = !_navMeshAgent.pathPending && _navMeshAgent.remainingDistance <= _navMeshAgent.stoppingDistance;

            // Mientras NO haya llegado, sigue huyendo sin disparar
            if (!hasArrived)
            {
                _isFleeing = true;
                if (_animator != null)
                {
                    _animator.SetBool("isRunningAway", true);
                    _animator.SetBool("isWalking", false);
                    _animator.SetBool("isInteracting", false);
                }
                return; //Corta aquí solo mientras corre
            }

            // Si YA ha llegado al destino de huida, se queda quieto
            //y empieza a disparar de nuevo si el jugador se acerca
            _isFleeing = false;
            _navMeshAgent.isStopped = true;
            if (_animator != null)
            {
                _animator.SetBool("isRunningAway", false);
            }

            // Comprueba si el jugador se ha vuelto a acercar para dispararle
            // (sin perseguirlo)
            float distAfterFlee = Vector3.Distance(transform.position, _player.transform.position);
            if (distAfterFlee <= _interactionRange)
            {
                //Comprueba donde está el jugador mirándole directamente
                Vector3 lookPos = new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z);
                transform.LookAt(lookPos);
                //Le dispara pero sin ir a por él
                if (_animator != null)
                {
                    _animator.SetBool("isInteracting", true);
                    _animator.SetBool("isWalking", false);
                }
            }
            //Si ha llegado al punto de huida y el jugador no está cerca,
            //te deja de disparar y no se vuelve a acercar al jugador, se queda 
            //en idle (quieto sin disparar)
            else
            {
                if (_animator != null)
                {
                    _animator.SetBool("isInteracting", false);
                    _animator.SetBool("isWalking", false);
                }
            }
            return;
        }

        //En caso de resetear la vida, hacemos que no huya y pueda volver
        // a perseguir al jugador
        else if (_isRunningAway)
        {
            _isRunningAway=false;
            _isFleeing=false;
            if(_animator!=null) _animator.SetBool("isRunningAway", false);            
        }

        //Declaro variable de distancia al jugador
        float distanceToPlayer = Vector3.Distance(transform.position, _player.transform.position);
        //si la distancia que calcula es menor o igual al rango de detección,
        //entonces el enemigo va hacia el jugador
        if (distanceToPlayer <= _interactionRange)
        {
            //Estado de interacción con el jugador, como en Unity
            _navMeshAgent.isStopped = true;
            Vector3 lookPos=new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z);
            transform.LookAt(lookPos);

            if (_animator != null)
            {
                _animator.SetBool("isInteracting", true);
                _animator.SetBool("isWalking", false);
            }
        }

        else if(distanceToPlayer <= _detectionRange){
            //Estado de caminar hacia el jugadorcomo en Unity
            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(_player.transform.position);
            // Mira al jugador solo en horizontal para no inclinarse
            Vector3 lookPos = new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z);
            transform.LookAt(lookPos);

            if(_animator != null)
            {
                _animator.SetBool("isWalking", true);
                _animator.SetBool("isInteracting", false);
            }
        }

        else
        {
           // Estado: idle como en Unity
            _navMeshAgent.isStopped = true;
            if (_animator != null)
            {
                _animator.SetBool("isWalking", false);
                _animator.SetBool("isInteracting", false);
            }
        }
    }


    IEnumerator JumpAcrossLink()
    {
        _isJumping=true;
    
        //Obtengo el link de salto
        OffMeshLinkData linkData = _navMeshAgent.currentOffMeshLinkData;
        Vector3 startPos = _navMeshAgent.transform.position;
        Vector3 endPos = linkData.endPos + Vector3.up * _navMeshAgent.baseOffset;

        // Dispara el estado jump -> in_air, como en Unity
        if (_animator != null)
        {
            _animator.SetTrigger("jumpTrigger");
            _animator.SetBool("isGrounded", false); 
        }

        //Cronómetro para el salto
        float elapsed = 0f;
        while (elapsed < _jumpDuration)
        {
            //Para que el salto dure lo mismo en todos los frames, 
            // aunque la velocidad de fotogramas cambie al correr el juego
            elapsed += Time.deltaTime;
            //Hago el cronómetro vaya de 0 (inicio del salto) a 1 (aterrizaje).
            float t = elapsed/_jumpDuration;

            // Interpolación lineal en horizontal + parábola en vertical
            float yOffset = _jumpHeight * 4.0f * (t-t*t);
            _navMeshAgent.transform.position = Vector3.Lerp(startPos,endPos,t) + Vector3.up * yOffset;

            //Pausa la rutina hasta el siguiente frame para que no se quede 
            // bloqueado el juego y se vea el salto
            yield return null;
        }

        //El enemigo va justo al punto final del salto
        _navMeshAgent.transform.position = endPos;
        //Terminado el salto, vuelve a tomar el control la NavMesh
        _navMeshAgent.CompleteOffMeshLink();

        // Aterriza: in_air -> land -> idle
        if (_animator != null)
        {
            _animator.SetBool("isGrounded",true);
        }

        //Para que se note la animación
        yield return new WaitForSeconds(0.2f);
        _isJumping = false;
    }
}



