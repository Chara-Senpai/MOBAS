using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrogStomp : MonoBehaviour
{
    public float radius = 5f;
    public float stunDuration = 0.5f;
    public float damagePerTick = 0f; // optional
    public float tickRate = 0.2f;    // how often stun refreshes
    public LayerMask enemyLayer;

    public Transform radiusVisual;

    private bool isActive;
    private float tickTimer;

    void Start()
    {
        UpdateRadiusVisual();
        if (radiusVisual != null)
            radiusVisual.gameObject.SetActive(false);
    }

    void Update()
    {
        // Toggle on/off
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isActive = !isActive;

            if (radiusVisual != null)
                radiusVisual.gameObject.SetActive(isActive);
        }

        if (!isActive)
            return;

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickRate)
        {
            tickTimer = 0f;
            ApplyAura();
        }
    }

    void UpdateRadiusVisual()
    {
        if (radiusVisual != null)
            radiusVisual.localScale = new Vector3(radius * 2f, 0.02f, radius * 2f);
    }

    void ApplyAura()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, enemyLayer);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out Stunnable stunnable))
                stunnable.Stun(stunDuration);

            if (damagePerTick > 0f &&
                hit.TryGetComponent(out Damageable damageable))
                damageable.TakeDamage(damagePerTick);
        }
    }

    
}
