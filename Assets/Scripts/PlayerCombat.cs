using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private SwordHitbox weaponHitbox;

    public void AnimEvent_EnableHitbox() => weaponHitbox.EnableHitbox();
    public void AnimEvent_DisableHitbox() => weaponHitbox.DisableHitbox();
}

