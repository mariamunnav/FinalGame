using UnityEngine;

public class SoldierHealth : MonoBehaviour
{
    //Definición de variables
    [SerializeField] private float _maxHealth=100f;
    //private float _currentHealth;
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

    /*void Update()
    {
        if (!_isDead && _currentHealth <= 0f)
        {
            Die();
        }
    }
    */


    //Para que sepa que está crítico y pase a walk away
    public bool IsLowHealth()
    {
        return _currentHealth <= (_maxHealth / 3f);
    }

    public void TakeDamage(int damage)
    {
        //Para que salpique sangre a la altura del pecho cada vez que le den
        if (_blood != null)
        {
            Instantiate(_blood, transform.position + Vector3.up * 1f, transform.rotation);
        }
        
        if(_isDead) return;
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
            anim.SetBool("isRunningAway", false);
            anim.SetBool("isWalking", false);
            anim.SetBool("isInteracting", false);
            anim.SetTrigger("dieTrigger");
        }

        //Desactivo la IA y el NavMesh para que no se mueva ni dispare muerto
        SoldierNavigator nav = GetComponent<SoldierNavigator>();
        if (nav != null) nav.enabled = false;
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null){
            agent.isStopped = true;
            agent.enabled = false;
        } 

        //Desactivo el collider para que las balas no caigan
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        //Desaparece el soldado después 2.5 segundos, lo que dura la animación
        Destroy(this.gameObject, 2.5f);

    }
}
