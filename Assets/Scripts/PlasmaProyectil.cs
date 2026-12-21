using UnityEngine;

public class PlasmaProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 35f;
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private int damage = 10;

    private Transform shooter;

    public void Initialize(Transform shooterTransform)
    {
        shooter = shooterTransform;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += transform.forward * (speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (shooter != null && other.transform.IsChildOf(shooter)) return;
        if (other.GetComponent<PlasmaProjectile>() != null) return;

        if (other.CompareTag("Player"))
        {
            // Aquí irá la llamada a la vida del Player
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}