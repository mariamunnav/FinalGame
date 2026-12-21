using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankPortalSpawner : MonoBehaviour
{
    [Header("Qué y dónde spawnear")]
    [SerializeField] private GameObject tankPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform exitPoint;

    [Header("Bajada por las escaleras")]
    [SerializeField] private bool exitAlongStairs = true;
    [SerializeField] private float exitSpeed = 2.5f;
    [SerializeField] [Range(0.2f, 0.95f)] private float levelOutStart = 0.7f;
    [SerializeField] private bool scaleUpOnExit = false;
    [SerializeField] private float startScaleMultiplier = 0.25f;

    [Header("Centrado y suelo automático")]
    [SerializeField] private bool alignCenterToSpawnPoint = true;
    [SerializeField] private bool snapToGround = true;
    [SerializeField] private float heightOffset = 0f;
    [SerializeField] private float groundCheckHeight = 2f;
    [SerializeField] private float groundCheckDepth = 10f;

    [Header("Ritmo y límite")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxAliveTanks = 3;
    [SerializeField] private bool spawnOnStart = true;

    [Header("Activación por distancia (opcional)")]
    [SerializeField] private bool requirePlayerInRange = false;
    [SerializeField] private float activationRange = 30f;

    private readonly List<GameObject> aliveTanks = new List<GameObject>();
    private Transform player;
    private float timer;

    private void Start()
    {
        if (tankPrefab == null)
        {
            Debug.LogWarning($"[{name}] Falta asignar Tank Prefab en TankPortalSpawner.");
        }

        timer = spawnOnStart ? 0f : spawnInterval;
    }

    private void Update()
    {
        if (tankPrefab == null) return;

        aliveTanks.RemoveAll(t => t == null);

        if (aliveTanks.Count >= maxAliveTanks) return;
        if (requirePlayerInRange && !IsPlayerInRange()) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnTank();
            timer = spawnInterval;
        }
    }

    private void SpawnTank()
    {
        Vector3 startSurface = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion fallbackRot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        if (exitAlongStairs && exitPoint != null)
        {
            Vector3 endSurface = exitPoint.position;
            if (snapToGround && TryFindGroundY(endSurface, null, out float groundY))
            {
                endSurface.y = groundY;
            }

            Vector3 delta = endSurface - startSurface;
            Vector3 flatDelta = new Vector3(delta.x, 0f, delta.z);
            Vector3 rawFwd = fallbackRot * Vector3.forward;
            Vector3 flatDir = flatDelta.sqrMagnitude > 0.0001f
                ? flatDelta.normalized
                : new Vector3(rawFwd.x, 0f, rawFwd.z).normalized;
            if (flatDir.sqrMagnitude < 0.0001f) flatDir = Vector3.forward;

            Quaternion flatRot = Quaternion.LookRotation(flatDir, Vector3.up);
            GameObject newTank = Instantiate(tankPrefab, startSurface, flatRot);
            aliveTanks.Add(newTank);

            StartCoroutine(ExitStairsRoutine(newTank, startSurface, endSurface, flatRot));
            return;
        }

        // Modo directo si todavía no hay Exit Point asignado
        GameObject tank = Instantiate(tankPrefab, startSurface, fallbackRot);
        aliveTanks.Add(tank);

        float targetY = startSurface.y;
        if (snapToGround && TryFindGroundY(startSurface, tank.transform, out float foundY))
        {
            targetY = foundY;
        }

        if (TryGetTankBounds(tank, out Bounds bounds))
        {
            Vector3 correction = Vector3.zero;
            if (alignCenterToSpawnPoint)
            {
                correction.x = startSurface.x - bounds.center.x;
                correction.z = startSurface.z - bounds.center.z;
            }
            correction.y = (targetY + heightOffset) - bounds.min.y;
            tank.transform.position += correction;
        }
        else
        {
            tank.transform.position += Vector3.up * ((targetY + heightOffset) - tank.transform.position.y);
        }
    }

    private IEnumerator ExitStairsRoutine(GameObject tank, Vector3 startSurface, Vector3 endSurface, Quaternion flatRot)
    {
        if (tank == null) yield break;

        // 1. Pausa temporalmente los scripts del objeto raíz mientras baja la rampa
        List<MonoBehaviour> pausedScripts = new List<MonoBehaviour>();
        foreach (MonoBehaviour mb in tank.GetComponents<MonoBehaviour>())
        {
            if (mb != null && mb.enabled)
            {
                mb.enabled = false;
                pausedScripts.Add(mb);
            }
        }

        // 2. Pasa los Rigidbodies a kinematic para que la física no lo desvíe en los escalones
        List<Rigidbody> rbs = new List<Rigidbody>();
        List<bool> wasKinematic = new List<bool>();
        foreach (Rigidbody rb in tank.GetComponentsInChildren<Rigidbody>(true))
        {
            rbs.Add(rb);
            wasKinematic.Add(rb.isKinematic);
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            rb.isKinematic = true;
        }

        // 3. Ignora las colisiones con el portal durante la salida
        Collider[] portalColliders = GetComponentsInChildren<Collider>(true);
        Collider[] tankColliders = tank.GetComponentsInChildren<Collider>(true);
        SetIgnoreCollisions(tankColliders, portalColliders, true);

        // 4. Calcula la altura del pivote respecto a la base de las orugas
        Vector3 localOffsetFromBottom = Vector3.zero;
        Vector3 originalScale = tank.transform.localScale;
        if (TryGetTankBounds(tank, out Bounds bounds))
        {
            Vector3 bottomCenter = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            localOffsetFromBottom = Quaternion.Inverse(flatRot) * (tank.transform.position - bottomCenter);
        }

        // 5. Calcula la inclinación de las escaleras
        Vector3 slopeDir = (endSurface - startSurface).normalized;
        Quaternion slopeRot = slopeDir.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(slopeDir, Vector3.up)
            : flatRot;

        float distance = Vector3.Distance(startSurface, endSurface);
        float duration = Mathf.Max(0.1f, distance / Mathf.Max(0.1f, exitSpeed));
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (tank == null) yield break;

            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 surfacePos = Vector3.Lerp(startSurface, endSurface, t);

            // Endereza suavemente el tanque al llegar al final de las escaleras
            float levelT = 0f;
            if (t > levelOutStart)
            {
                levelT = Mathf.SmoothStep(0f, 1f, (t - levelOutStart) / (1f - levelOutStart));
            }
            Quaternion currentRot = Quaternion.Slerp(slopeRot, flatRot, levelT);

            Vector3 currentOffset = localOffsetFromBottom;
            if (scaleUpOnExit)
            {
                float scaleProgress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.35f));
                float scaleFactor = Mathf.Lerp(startScaleMultiplier, 1f, scaleProgress);
                tank.transform.localScale = originalScale * scaleFactor;
                currentOffset *= scaleFactor;
            }

            tank.transform.rotation = currentRot;
            tank.transform.position = surfacePos + Vector3.up * heightOffset + currentRot * currentOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (tank == null) yield break;

        // 6. Asienta el tanque plano sobre el suelo final
        tank.transform.localScale = originalScale;
        tank.transform.rotation = flatRot;
        tank.transform.position = endSurface + Vector3.up * heightOffset + flatRot * localOffsetFromBottom;

        // 7. Reactiva colisiones, físicas e IA
        SetIgnoreCollisions(tankColliders, portalColliders, false);

        for (int i = 0; i < rbs.Count; i++)
        {
            if (rbs[i] != null)
            {
                rbs[i].isKinematic = wasKinematic[i];
            }
        }

        foreach (MonoBehaviour mb in pausedScripts)
        {
            if (mb != null)
            {
                mb.enabled = true;
            }
        }
    }

    private void SetIgnoreCollisions(Collider[] a, Collider[] b, bool ignore)
    {
        foreach (Collider ca in a)
        {
            if (ca == null || !ca.enabled || !ca.gameObject.activeInHierarchy) continue;
            foreach (Collider cb in b)
            {
                if (cb == null || !cb.enabled || !cb.gameObject.activeInHierarchy) continue;
                Physics.IgnoreCollision(ca, cb, ignore);
            }
        }
    }

    private bool TryFindGroundY(Vector3 position, Transform ignoredTank, out float groundY)
    {
        groundY = position.y;
        Vector3 rayOrigin = new Vector3(position.x, position.y + groundCheckHeight, position.z);
        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            Vector3.down,
            groundCheckHeight + groundCheckDepth,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        float closestDist = float.MaxValue;
        bool found = false;

        foreach (RaycastHit hit in hits)
        {
            Transform ht = hit.collider.transform;
            if (ignoredTank != null && (ht == ignoredTank || ht.IsChildOf(ignoredTank))) continue;
            if (ht == transform || ht.IsChildOf(transform)) continue;
            if (aliveTanks.Exists(t => t != null && (ht == t.transform || ht.IsChildOf(t.transform)))) continue;
            if (ht.GetComponentInParent<TankProyectile>() != null) continue;
            if (ht.CompareTag("Player")) continue;

            if (hit.distance < closestDist)
            {
                closestDist = hit.distance;
                groundY = hit.point.y;
                found = true;
            }
        }

        return found;
    }

    private bool TryGetTankBounds(GameObject tank, out Bounds totalBounds)
    {
        MeshRenderer[] renderers = tank.GetComponentsInChildren<MeshRenderer>();
        bool hasBounds = false;
        totalBounds = new Bounds();

        foreach (MeshRenderer r in renderers)
        {
            if (!r.enabled) continue;
            if (!hasBounds)
            {
                totalBounds = r.bounds;
                hasBounds = true;
            }
            else
            {
                totalBounds.Encapsulate(r.bounds);
            }
        }

        return hasBounds;
    }

    private bool IsPlayerInRange()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null) return false;
            player = playerObj.transform;
        }

        float distSqr = (player.position - transform.position).sqrMagnitude;
        return distSqr <= activationRange * activationRange;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 start = spawnPoint != null ? spawnPoint.position : transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(start, 0.35f);

        if (exitAlongStairs && exitPoint != null)
        {
            Vector3 end = exitPoint.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(end, 0.35f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, end);
        }
        else
        {
            Vector3 fwd = spawnPoint != null ? spawnPoint.forward : transform.forward;
            Gizmos.DrawRay(start, fwd * 3f);
        }

        if (requirePlayerInRange)
        {
            Gizmos.color = new Color(0.6f, 0.2f, 1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, activationRange);
        }
    }
}