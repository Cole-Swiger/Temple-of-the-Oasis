using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 25;
    [SerializeField] private LayerMask targetLayers;

    private Collider hitboxCollider;
    private readonly HashSet<Collider> hitTargets = new HashSet<Collider>();

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        hitboxCollider.isTrigger = true;
        hitboxCollider.enabled = false;
    }

    // Called via Animation Event when the active swing frames start
    public void EnableHitbox()
    {
        hitTargets.Clear();
        hitboxCollider.enabled = true;
    }

    // Called via Animation Event when the active swing frames end
    public void DisableHitbox()
    {
        hitboxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("collision detected");
        // Ignore objects not on target layers
        if ((targetLayers.value & (1 << other.gameObject.layer)) == 0) return;

        // Prevent hitting the same target twice in one swing
        if (hitTargets.Contains(other)) return;
        hitTargets.Add(other);

        // Apply damage (swap IDamageable/Health with your enemy health component)
        /*if (other.TryGetComponent(out Health enemyHealth))
        {
            enemyHealth.TakeDamage(damage);
        }*/
    }
}
