using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TankEnemy : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform target; // Vacío = busca el tag "Player"
    [SerializeField] private float targetHeightOffset = 1f;

    [Header("Movimiento y parada")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float stopDistance = 10f;
    [Tooltip("Pon 90, -90 o 180 si el tanque avanza de lado o marcha atrás")]
    [SerializeField] private float hullYawOffset = 0f;
    [Tooltip("Evita que los Rigidbody/joints internos del pack peleen con el movimiento")]
    [SerializeField] private bool makeChildRigidbodiesKinematic = true;

    [Header("Ruedas")]
    [Tooltip("Arrastra los padres: IdlerWheels, SprocketWheels, SupportWheels, RoadWheels_Front, RoadWheels_Rear")]
    [SerializeField] private Transform[] wheelGroups;
    [SerializeField] private Transform[] extraWheels;
    [SerializeField] private float wheelRadius = 0.35f;
    [SerializeField] private Vector3 wheelLocalSpinAxis = Vector3.right;

    [Header("Orugas (Track Belts)")]
    [SerializeField] private Renderer leftTrackRenderer;  // Track_Belt_L
    [SerializeField] private Renderer rightTrackRenderer; // Track_Belt_R
    [SerializeField] private float trackScrollMultiplier = 0.25f;
    [SerializeField] private float trackTurnFactor = 1.2f;
    [Tooltip("Usa (0, 1) o (1, 0) según la textura; pon -1 para invertir el sentido")]
    [SerializeField] private Vector2 trackScrollDirection = new Vector2(0f, 1f);

    [Header("Torreta y disparo")]
    [SerializeField] private Transform turret;    // Turret_Base
    [SerializeField] private Transform barrel;    // Barrel_Base (opcional)
    [SerializeField] private Transform firePoint; // FirePoint en la punta del cañón
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float fireRange = 12f; // Mayor que stopDistance (10) para disparar nada más parar
    [SerializeField] private float fireCooldown = 2f;
    [SerializeField] private float turretTurnSpeed = 120f;
    [SerializeField] private float aimAngleTolerance = 8f;
    [SerializeField] private float turretYawOffset = 0f;

    [Header("Retroceso del cañón (opcional)")]
    [SerializeField] private float recoilDistance = 0.2f;
    [SerializeField] private float recoilReturnSpeed = 2.5f;
    [SerializeField] private Vector3 recoilLocalAxis = new Vector3(0f, 0f, -1f);

    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    private readonly List<Transform> allWheels = new List<Transform>();
    private Material leftTrackMat;
    private Material rightTrackMat;
    private int leftTexId = -1;
    private int rightTexId = -1;

    private NavMeshAgent agent;
    private float cooldownTimer;
    private float previousYaw;
    private Vector3 barrelInitialLocalPos;
    private float currentRecoil;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.angularSpeed = turnSpeed;
            agent.stoppingDistance = stopDistance;
            // Controlamos la rotación manualmente para respetar hullYawOffset
            agent.updateRotation = false;
        }

        // Con NavMeshAgent, todos los Rigidbodies (incluido el padre) deben ser kinemáticos
        // para que las físicas no peleen con la navegación.
        if (makeChildRigidbodiesKinematic)
        {
            foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>(true))
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
        }

        if (barrel != null)
        {
            barrelInitialLocalPos = barrel.localPosition;
        }

        // Recopilar las ruedas hijas de cada grupo
        if (wheelGroups != null)
        {
            for (int i = 0; i < wheelGroups.Length; i++)
            {
                Transform group = wheelGroups[i];
                if (group == null) continue;
                for (int j = 0; j < group.childCount; j++)
                {
                    allWheels.Add(group.GetChild(j));
                }
            }
        }

        if (extraWheels != null)
        {
            for (int i = 0; i < extraWheels.Length; i++)
            {
                if (extraWheels[i] != null) allWheels.Add(extraWheels[i]);
            }
        }

        SetupTrackMaterial(leftTrackRenderer, out leftTrackMat, out leftTexId);
        SetupTrackMaterial(rightTrackRenderer, out rightTrackMat, out rightTexId);

        previousYaw = transform.eulerAngles.y;
    }

    private void Start()
    {
        FindPlayerIfMissing();
        // Engancha el tanque al NavMesh más cercano si nació ligeramente fuera o hundido
        if (agent != null && !agent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
        }
    }

    private void Update()
    {
        // 1. Recuperación visual del retroceso del cañón
        if (barrel != null)
        {
            currentRecoil = Mathf.MoveTowards(currentRecoil, 0f, recoilReturnSpeed * Time.deltaTime);
            barrel.localPosition = barrelInitialLocalPos + recoilLocalAxis.normalized * currentRecoil;
        }

        if (target == null)
        {
            FindPlayerIfMissing();
            return;
        }

        cooldownTimer -= Time.deltaTime;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float distanceToTarget = toTarget.magnitude;

        // 2. Movimiento con NavMeshAgent y rotación del chasis
        float forwardMoved = 0f;

        if (agent != null && agent.isOnNavMesh)
        {
            Debug.Log($"OnNavMesh: {agent.isOnNavMesh} | Dist: {distanceToTarget:F1} | StopDist: {agent.stoppingDistance} | Path: {agent.pathStatus} | Vel: {agent.velocity.magnitude:F2}");
            agent.SetDestination(target.position);

            Vector3 velocity = agent.velocity;
            velocity.y = 0f;

            if (velocity.sqrMagnitude > 0.05f)
            {
                Quaternion desiredHullRot = Quaternion.LookRotation(velocity.normalized) * Quaternion.Euler(0f, hullYawOffset, 0f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredHullRot, turnSpeed * Time.deltaTime);
                forwardMoved = velocity.magnitude * Time.deltaTime;
            }
        }

        // 3. Animación de ruedas y desplazamiento de orugas
        float yawDeltaDeg = Mathf.DeltaAngle(previousYaw, transform.eulerAngles.y);
        previousYaw = transform.eulerAngles.y;

        RotateWheels(forwardMoved);

        float turnTrackDelta = yawDeltaDeg * Mathf.Deg2Rad * trackTurnFactor;
        ScrollTrack(leftTrackMat, leftTexId, forwardMoved + turnTrackDelta);
        ScrollTrack(rightTrackMat, rightTexId, forwardMoved - turnTrackDelta);

        // 4. Apuntado de la torreta y disparo
        UpdateTurretAndFire(distanceToTarget);
    }

    private void RotateWheels(float forwardMoved)
    {
        if (allWheels.Count == 0 || wheelRadius <= 0.01f || Mathf.Abs(forwardMoved) < 0.00001f)
        {
            return;
        }

        float angleDeg = (forwardMoved / wheelRadius) * Mathf.Rad2Deg;
        Vector3 axis = wheelLocalSpinAxis.sqrMagnitude > 0.0001f ? wheelLocalSpinAxis.normalized : Vector3.right;

        for (int i = 0; i < allWheels.Count; i++)
        {
            if (allWheels[i] != null)
            {
                allWheels[i].Rotate(axis, angleDeg, Space.Self);
            }
        }
    }

    private void SetupTrackMaterial(Renderer rend, out Material mat, out int texId)
    {
        mat = null;
        texId = -1;
        if (rend == null) return;

        // .material crea una instancia propia para que varios tanques no compartan el scroll
        mat = rend.material;
        if (mat.HasProperty(BaseMapId)) texId = BaseMapId;
        else if (mat.HasProperty(MainTexId)) texId = MainTexId;
    }

    private void ScrollTrack(Material mat, int texId, float deltaDistance)
    {
        if (mat == null || texId == -1 || Mathf.Abs(deltaDistance) < 0.00001f) return;

        Vector2 offset = mat.GetTextureOffset(texId);
        offset += trackScrollDirection * (deltaDistance * trackScrollMultiplier);
        mat.SetTextureOffset(texId, offset);
    }

    private void UpdateTurretAndFire(float horizontalDistance)
    {
        if (turret == null) return;

        Vector3 dirToTarget = target.position - turret.position;
        dirToTarget.y = 0f;
        if (dirToTarget.sqrMagnitude < 0.01f) return;

        Quaternion desiredTurretRot = Quaternion.LookRotation(dirToTarget) * Quaternion.Euler(0f, turretYawOffset, 0f);
        turret.rotation = Quaternion.RotateTowards(turret.rotation, desiredTurretRot, turretTurnSpeed * Time.deltaTime);

        if (firePoint == null || projectilePrefab == null) return;

        float angleDiff = Quaternion.Angle(turret.rotation, desiredTurretRot);
        if (horizontalDistance <= fireRange && angleDiff <= aimAngleTolerance && cooldownTimer <= 0f)
        {
            Fire();
            cooldownTimer = fireCooldown;
        }
    }

    private void Fire()
    {
        Vector3 aimPoint = target.position + Vector3.up * targetHeightOffset;
        Vector3 shootDir = (aimPoint - firePoint.position).normalized;
        Quaternion shootRot = Quaternion.LookRotation(shootDir);

        GameObject projObj = Instantiate(projectilePrefab, firePoint.position, shootRot);
        if (projObj.TryGetComponent(out TankProyectile projectile))
        {
            projectile.Initialize(gameObject, shootDir);
        }

        if (barrel != null)
        {
            currentRecoil = recoilDistance;
        }
    }

    private void FindPlayerIfMissing()
    {
        if (target != null) return;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) target = playerObj.transform;
    }

    private void OnDestroy()
    {
        if (leftTrackMat != null) Destroy(leftTrackMat);
        if (rightTrackMat != null) Destroy(rightTrackMat);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, stopDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, fireRange);

        if (firePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(firePoint.position, firePoint.forward * 3f);
        }
    }
}