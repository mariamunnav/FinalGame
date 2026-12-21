using UnityEngine;

public class RobotBoss : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform player;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float rotationSpeed = 6f;
    [SerializeField] private float stopDistance = 12f;
    [SerializeField] private float detectionRange = 50f;

    [Header("Disparo de plasma")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;
    [SerializeField] private float aimHeightOffset = 1f;
    [SerializeField] private bool shootWhileWalking = false;

    [Header("Parámetros Animator")]
    [SerializeField] private string isWalkingParam = "IsWalking";
    [SerializeField] private string isShootingParam = "IsShooting";

    private Animator animator;
    private float nextFireTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogError($"[{name}] No tiene componente Animator.", this);
        else if (animator.runtimeAnimatorController == null)
            Debug.LogError($"[{name}] El Animator NO tiene Controller asignado.", this);
    }

    private void Start()
    {
        SetAnimationState(false, false);
    }

    private void Update()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            SetAnimationState(false, false);
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        float distance = direction.magnitude;

        if (distance > detectionRange)
        {
            SetAnimationState(false, false);
            return;
        }

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (distance <= stopDistance)
        {
            SetAnimationState(false, true);
            TryShoot();
        }
        else
        {
            transform.position += direction.normalized * (moveSpeed * Time.deltaTime);
            SetAnimationState(true, false);

            if (shootWhileWalking)
                TryShoot();
        }
    }

    private void TryShoot()
    {
        if (projectilePrefab == null || firePoint == null) return;
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;

        Vector3 targetPos = player.position + Vector3.up * aimHeightOffset;
        Vector3 shootDir = (targetPos - firePoint.position).normalized;
        Quaternion rotation = Quaternion.LookRotation(shootDir);

        GameObject bolt = Instantiate(projectilePrefab, firePoint.position, rotation);
        PlasmaProjectile projectile = bolt.GetComponent<PlasmaProjectile>();
        if (projectile != null)
            projectile.Initialize(transform);
    }

    private void SetAnimationState(bool isWalking, bool isShooting)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        animator.SetBool(isWalkingParam, isWalking);
        animator.SetBool(isShootingParam, isShooting);
    }
}