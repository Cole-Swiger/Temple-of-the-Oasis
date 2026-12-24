using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    [SerializeField] private LayerMask targetLayers; //target objects
    [SerializeField] private LayerMask wallLayer; //blocking layer
    [SerializeField] private Transform attackerOrigin; //player root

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
        if ((targetLayers.value & (1 << other.gameObject.layer)) == 0) 
        {
            Debug.Log("Collision ignored");
            return;
        }

        // Get the closest point on the target's collider to the attacker
        Vector3 startPoint = attackerOrigin.position + Vector3.up * 1.0f; // Chest height
        Vector3 targetPoint = other.ClosestPoint(startPoint);

        // Cast a line between the attacker and the target looking only for walls
        if (Physics.Linecast(startPoint, targetPoint, wallLayer))
        {
            // A wall is blocking the swing—ignore this collision
            Debug.Log("Collision blocked");
            return;
        }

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
