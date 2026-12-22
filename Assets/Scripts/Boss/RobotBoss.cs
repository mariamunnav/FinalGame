using UnityEngine;
using UnityEngine.AI;

public class RobotBoss : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform player;

    [Header("Movimiento")]
    [SerializeField] private float rotationSpeed = 6f;
    [SerializeField] private float stopDistance = 12f;
    [SerializeField] private float detectionRange = 50f;

    [Header("Disparo de plasma")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;
    [SerializeField] private float aimHeightOffset = 1.5f;
    [SerializeField] private bool shootWhileWalking = true;

    [Header("Parámetros Animator")]
    [SerializeField] private string isWalkingParam = "IsWalking";
    [SerializeField] private string isShootingParam = "IsShooting";

    private Animator animator;
    private NavMeshAgent agent;
    private float nextFireTime;
    private bool hasWalkingParam;
    private bool hasShootingParam;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
        {
            Debug.LogError($"[{name}] No tiene componente Animator en hijos.", this);
        }
        else if (animator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == isWalkingParam && param.type == AnimatorControllerParameterType.Bool)
                    hasWalkingParam = true;
                if (param.name == isShootingParam && param.type == AnimatorControllerParameterType.Bool)
                    hasShootingParam = true;
            }
        }

        if (agent != null)
            agent.stoppingDistance = stopDistance;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        SetAnimationState(false, false);
    }

    private void Update()
    {
        if (player == null || !player.gameObject.activeInHierarchy || agent == null || !agent.isOnNavMesh)
        {
            SetAnimationState(false, false);
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        float distance = direction.magnitude;

        if (distance > detectionRange)
        {
            agent.isStopped = true;
            SetAnimationState(false, false);
            return;
        }

        // Rotar suavemente hacia el jugador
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
            agent.isStopped = true;
            SetAnimationState(false, true);
            TryShoot();
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            SetAnimationState(true, shootWhileWalking);

            if (shootWhileWalking)
                TryShoot();
        }
    }

    private void TryShoot()
    {
        if (projectilePrefab == null || firePoint == null || player == null) return;
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;

        Vector3 targetPos = player.position + Vector3.up * aimHeightOffset;
        Vector3 shootDir = targetPos - firePoint.position;

        if (shootDir.sqrMagnitude < 0.001f) return;

        Quaternion rotation = Quaternion.LookRotation(shootDir.normalized);
        GameObject bolt = Instantiate(projectilePrefab, firePoint.position, rotation);

        PlasmaProjectile projectile = bolt.GetComponent<PlasmaProjectile>();
        if (projectile != null)
            projectile.Initialize(transform);
    }

    private void SetAnimationState(bool isWalking, bool isShooting)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        if (hasWalkingParam)
            animator.SetBool(isWalkingParam, isWalking);
        if (hasShootingParam)
            animator.SetBool(isShootingParam, isShooting);
    }
}