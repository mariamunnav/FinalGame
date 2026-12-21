
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public Vector2 move,mousePos;
    bool jump, isGrounded;

    Rigidbody rb;
    Animator animator;

    public Vector3 _lookAtPos;
    [SerializeField] float speed = 4f;
    [SerializeField] float ThrustForce = 10000f;


    //Variables de disparo y apuntado con el ratón
    RaycastHit _hitMouse; // Guarda la información del punto donde choca el rayo del ratón
    [SerializeField] LayerMask _clickableLayers; // Permite elegir en el Inspector qué capas puede detectar el ratón
    [SerializeField] private GameObject  _rocketPrefab; 
    [SerializeField] Transform _fireStartPos;
    [SerializeField] Transform _model;
    [SerializeField] float _rotationSpeed=720f; //Giro hacia el ratón
    [SerializeField] float _modelYawOffset=0f;
   

    //Suelo y saltos
    [SerializeField] LayerMask _groundLayers;   // marca "Ground" en el Inspector
    [SerializeField] int _maxJumps = 2;
    int _jumpsLeft;
    int _groundContacts;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        _jumpsLeft = _maxJumps;      
        // Inicializa el punto de mira delante del jugador para que no mire a (0,0,0) al empezar
        _lookAtPos=transform.position+transform.forward*5f;
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = _groundContacts > 0;

        if (_groundContacts > 0 && rb.linearVelocity.y <= 0.1f)
        _jumpsLeft = _maxJumps;
        Move();
        if (jump)
        {
        Jump();
        }
        
        UpdateMousePosInWorld();
        LookAtMouse();

        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool("isGrounded", isGrounded);
        }
    }

    private void Move()
    {
        //Movimiento del personaje alineado con el mundo
        Vector3 dir = new Vector3(move.x, 0, move.y);
        //Vector3 dir = transform.right * move.x + transform.forward * move.y;
        Vector3 v = rb.linearVelocity;
        rb.linearVelocity = new Vector3(dir.x * speed, v.y, dir.z * speed);
    }
        
    
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    private void Jump()
    {
        jump = false;
        if (_jumpsLeft <= 0) return;
        _jumpsLeft--;

        Vector3 v = rb.linearVelocity;
        v.y = 0;
        rb.linearVelocity = v;
        rb.AddForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);

        if (animator != null)
        {
            animator.SetTrigger("jump");
        }
    }
   
   
   
   public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Trigger con: " + other.name + " | esSuelo: " + IsGround(other) + " | contactos: " + _groundContacts);
        if (IsGround(other)) _groundContacts++;
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsGround(other)) _groundContacts--;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed) Fire();
    }

    private void UpdateMousePosInWorld()
    {
        if (Camera.main==null || Mouse.current==null) return;    
        // Lee el ratón directamente en cada frame sin depender de OnMouseMove
        mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if(Physics.Raycast(ray, out _hitMouse, 1000f, _clickableLayers))
        {
            _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z);
        } 
    }

    private void Fire()
    {   
        //Compruebo asignaciones
        if(_rocketPrefab == null || _fireStartPos == null) return;

        //Actualizo posición del ratón en el mundo antes de disparar
        UpdateMousePosInWorld();//lo llamo porque si no podría disparar a un punto desfasado si 
        //le doy a click varias veces

        // Alineación horizontal del plasma desde donde sale hasta donde 
        // apunta el ratón para disparar en esa dirección
        Vector3 target = new Vector3(_lookAtPos.x, _fireStartPos.position.y, _lookAtPos.z);
        //Normalizo a uno
        Vector3 shootDir = (target - _fireStartPos.position).normalized;
        //Compruebo error de disparar en el mismo punto desde donde sale el plasma
        if(shootDir.sqrMagnitude < 0.001f) shootDir = transform.forward; 

        //Convierte el vector en rotación de Unity para que el eje azul del plasma
        //apunte al objetivo, se crea con Instantiate el plasma ya orientado al sitio
        Quaternion projectileRot = Quaternion.LookRotation(shootDir);
        Instantiate(_rocketPrefab, _fireStartPos.position, projectileRot);

        if (animator != null)
        {
            animator.SetTrigger("shoot");
        }
    }

    private void LookAtMouse()
    {
        Vector3 dir = _lookAtPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.04f) return;

        Quaternion targetRotation = Quaternion.LookRotation(dir)* Quaternion.Euler(0f, _modelYawOffset, 0f);
        transform.rotation = Quaternion.RotateTowards(_model.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }

    bool IsGround(Collider other)
    {
        return (_groundLayers.value & (1 << other.gameObject.layer)) != 0;
    }

    // Ayuda visual en la ventana Scene para comprobar exactamente hacia dónde apunta
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        if (_fireStartPos != null)
        {
            Vector3 target = new Vector3(_lookAtPos.x, _fireStartPos.position.y, _lookAtPos.z);
            Gizmos.DrawLine(_fireStartPos.position, target);
            Gizmos.DrawWireSphere(target, 0.15f);
        }
    }

}

