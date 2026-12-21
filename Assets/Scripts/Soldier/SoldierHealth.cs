using UnityEngine;
using System.Collections;

public class SoldierHealth : MonoBehaviour
{
    //Definición de variables
    [SerializeField] private float _maxHealth=100f;
    private float _currentHealth;
    [SerializeField] private HealthSoldierBar _healthBar;
    private bool _isDead = false;

    //Para las partículas efecto sangre
    [SerializeField] private GameObject _blood;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Al aparecer tiene su vida al max
        _currentHealth=_maxHealth;
        //Si tiene una barra de vida asignada
        if (_healthBar != null)
        {
            //Le indica su max valor
            _healthBar._maxValue=_maxHealth;
            //Le llena la barra 
            _healthBar.UpdateBar(_currentHealth);
        } 
    }

    // Para que otros scripts (como SoldierNavigator) puedan comprobar si ha muerto
    public bool IsDead()
    {
      return _isDead;  
    }


    //Para que sepa que está crítico y pase a walk away
    public bool IsLowHealth()
    {
        return _currentHealth <= (_maxHealth / 3f);
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return; 
        //Para que salpique sangre a la altura del pecho cada vez que le den
        if (_blood != null)
        {
            Instantiate(_blood, transform.position + Vector3.up * 1f, transform.rotation);
        }
        
        //Resto daño a su vida actual
        _currentHealth-=damage;
        //Por seguridad, no hay vida en negativo
        if(_currentHealth<0f) _currentHealth=0f;
        //Voy bajando el relleno de vida en pantalla según reciba
        if (_healthBar != null)
        {
            _healthBar.UpdateBar(_currentHealth);
        }
        //Si llega a cero muere
        if (_currentHealth<=0f)
        {
            Die();
        }
    }
    

   private void Die()
    {
        //Por si impactan proyectiles casi a la vez
        if(_isDead) return;
        _isDead=true;

        //Activo la animación de muerte
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.ResetTrigger("jumpTrigger");
            anim.SetBool("isGrounded", true);
            anim.SetBool("isRunningAway", false);
            anim.SetBool("isWalking", false);
            anim.SetBool("isInteracting", false);
            anim.SetTrigger("dieTrigger");
        }

        //Desactivo la IA y el NavMesh para que no se mueva ni dispare muerto
        SoldierNavigator nav = GetComponent<SoldierNavigator>();
        if (nav != null)
        {
            nav.StopAllCoroutines();
            nav.enabled = false;            
        } 
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null){
            agent.isStopped = true;
            agent.enabled = false;
        } 

        //Desactivo el collider para que las balas no caigan
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        StartCoroutine(FallToGround());

        //Desaparece el soldado después 2.5 segundos, lo que dura la animación
        Destroy(this.gameObject, 2.5f);

    }

    //Para si el jugador lo mata en el aire, que vuelva al suelo y se muera en el
    //mismo punto donde le ha alcanzado saltando
    private IEnumerator FallToGround()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out hit, 20f))
        {
            float groundY = hit.point.y;
            float fallSpeed = 0f;
            float gravity = 15f;

            while (transform.position.y > groundY + 0.02f)
            {
                fallSpeed += gravity * Time.deltaTime;
                Vector3 pos = transform.position;
                pos.y = Mathf.Max(groundY, pos.y - fallSpeed * Time.deltaTime);
                transform.position = pos;
                yield return null;
            }
        }
    }
}
