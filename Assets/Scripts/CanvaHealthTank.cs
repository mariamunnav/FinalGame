using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvaHealthTank : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damagePerPlasmaHit = 25f;
    [SerializeField] private bool destroyOnDeath = true;

    [Header("UI (World Space)")]
    [SerializeField] private Transform healthCanvas;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private bool mirarCamara = true;
    [SerializeField] private bool hideWhenFull = false;
    [SerializeField] private Color fullColor = new Color(0.2f, 0.85f, 0.25f);
    [SerializeField] private Color midColor = new Color(0.95f, 0.8f, 0.15f);
    [SerializeField] private Color lowColor = new Color(0.9f, 0.2f, 0.2f);

    [Header("Detección de proyectiles")]
    [SerializeField] private bool detectByCollider = true;
    [SerializeField] private string projectileTag = "Plasma";
    [SerializeField] private string projectileNameContains = "Plasma";
    [SerializeField] private bool destroyProjectileOnHit = true;
    [SerializeField] private bool logHits = false;

    private float currentHealth;
    private bool isDead;
    private Transform camTransform;
    private readonly HashSet<GameObject> processedProjectiles = new HashSet<GameObject>();

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        if (healthCanvas == null && healthSlider != null)
        {
            Canvas canvas = healthSlider.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.renderMode == RenderMode.WorldSpace)
            {
                healthCanvas = canvas.transform;
            }
        }

        currentHealth = Mathf.Max(1f, maxHealth);
        UpdateUI();
    }

    private void LateUpdate()
    {
        if (!mirarCamara || healthCanvas == null) return;

        if (camTransform == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam == null) return;
            camTransform = mainCam.transform;
        }

        // Orienta solo el Canvas hacia la cámara, sin girar el tanque
        healthCanvas.rotation = camTransform.rotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!detectByCollider || isDead || other == null) return;
        TryProcessHit(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!detectByCollider || isDead || collision == null || collision.collider == null) return;
        TryProcessHit(collision.collider.gameObject);
    }

    private void TryProcessHit(GameObject hitObject)
    {
        if (hitObject == null) return;

        if (logHits)
        {
            Debug.Log($"[{name}] Impacto con '{hitObject.name}' (Tag: {hitObject.tag})");
        }

        if (!IsPlasmaProjectile(hitObject)) return;

        if (processedProjectiles.Count > 24)
        {
            processedProjectiles.RemoveWhere(go => go == null);
        }

        if (!processedProjectiles.Add(hitObject)) return;

        TakeDamage(damagePerPlasmaHit);

        if (destroyProjectileOnHit && hitObject != null)
        {
            Destroy(hitObject);
        }
    }

    private bool IsPlasmaProjectile(GameObject hitObject)
    {
        if (!string.IsNullOrEmpty(projectileTag) &&
            string.Equals(hitObject.tag, projectileTag, StringComparison.Ordinal))
        {
            return true;
        }

        if (!string.IsNullOrEmpty(projectileNameContains) &&
            hitObject.name.IndexOf(projectileNameContains, StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return true;
        }

        return false;
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        UpdateUI();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void UpdateUI()
    {
        float ratio = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = 1f;
            healthSlider.value = ratio;

            bool shouldShow = !hideWhenFull || ratio < 0.999f;
            if (healthSlider.gameObject.activeSelf != shouldShow)
            {
                healthSlider.gameObject.SetActive(shouldShow);
            }
        }

        if (fillImage != null)
        {
            fillImage.color = ratio > 0.5f
                ? Color.Lerp(midColor, fullColor, (ratio - 0.5f) * 2f)
                : Color.Lerp(lowColor, midColor, ratio * 2f);
        }
    }

    private void Die()
    {
        isDead = true;

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }
}