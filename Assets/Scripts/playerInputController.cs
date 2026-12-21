//using System.Numerics;
//using System.Numerics;
//using System.Numerics;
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
    float directionX, directionZ;
    [SerializeField] float speed = 1f;
    [SerializeField] float ThrustForce = 10000f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    RaycastHit _hitMouse; // Guarda la información del punto donde choca el rayo del ratón
    [SerializeField] LayerMask _clickableLayers; // Permite elegir en el Inspector qué capas puede detectar el ratón
    [SerializeField] private GameObject  _rocketPrefab; 
    [SerializeField] Transform _fireStartPos;
    [SerializeField] Transform _model;
    [SerializeField] LayerMask _groundLayers;   // marca "Ground" en el Inspector
    [SerializeField] int _maxJumps = 5;
    int _jumpsLeft;
    int _groundContacts;
    void Start()
    {
        //rb = GetComponentInChildren<Rigidbody>();
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        _jumpsLeft = _maxJumps;
        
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
        
        LookAtMouse();

        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool("isGrounded", isGrounded);
        }
    }
    private void Move(){

        //directionX = move.x;
        //directionZ = move.y;

        //transform.Translate(directionX * speed * Time.deltaTime, 0, directionZ * Time.deltaTime * speed);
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
        /*Debug.Log("Jumping!");//Para ver en la consola si está corriendo en Unity
        //if (!isGrounded) return;
        //rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        Vector3 v = rb.linearVelocity;
        v.y = 0;
        rb.linearVelocity = v;
        rb.AddForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        //rb.GetAccumulatedForce(Vector3.down,)
        jump = false;*/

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
        Debug.Log("Trigger con: " + other.name + " | esSuelo: " + IsGround(other) + " | contactos: " + _groundContacts);
        if (IsGround(other)) _groundContacts++;
    }
    private void OnTriggerExit(Collider other)
    {
        if (IsGround(other)) _groundContacts--;
    }
    public void OnAttack(InputValue value)
    {
        if (value.isPressed) Fire(); // un disparo por cada clic
    }
    public void OnMouseMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        mousePos = input; // Guardamos la posición del mouse en coordenadas de pantalla en un Vector 2D
        UpdateMousePosInWorld(); // Hay que convertir las coordenadas de pantalla (en 2D, X e Y), a coordenadas 3D (X, Y, Z) del mundo.
    }
    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
       if (Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers))
        {
            Debug.Log("El ratón choca con: " + _hitMouse.collider.name + " en " + _hitMouse.point);
            _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z);
        }
    }

    private void Fire()
    {
        UpdateMousePosInWorld();//lo llamo porque si no podría disparar a un punto desfasado si 
        //le doy a click varias veces
        Vector3 target = new Vector3(_lookAtPos.x, _fireStartPos.position.y, _lookAtPos.z);
        RocketMover newProjectile = Instantiate(_rocketPrefab, _fireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();
        newProjectile.transform.LookAt(target);
        if (animator != null)
        {
            animator.SetTrigger("shoot");
        }
    }

    private void LookAtMouse()
    {
         Vector3 dir = _lookAtPos - transform.position;
    dir.y = 0;
    if (dir.sqrMagnitude < 0.25f) return;
    Quaternion target = Quaternion.LookRotation(dir);
    _model.rotation = Quaternion.RotateTowards(_model.rotation, target, 180f * Time.deltaTime);
    }

    bool IsGround(Collider other)
    {
        return (_groundLayers.value & (1 << other.gameObject.layer)) != 0;
    }

}

