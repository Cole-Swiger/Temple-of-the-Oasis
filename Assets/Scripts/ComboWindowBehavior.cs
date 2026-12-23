using UnityEngine;

public class ComboWindowBehaviour : StateMachineBehaviour
{
    [SerializeField] private float _openTime = 0.8f;
    [SerializeField] private float _closeTime = 1.05f;
    [SerializeField] private float _jumpBufferTime = 0.5f;
    [SerializeField] private SwordHitbox weaponHitbox;

    private static readonly int CanComboHash = Animator.StringToHash("CanCombo");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int JumpBufferHash = Animator.StringToHash("JumpBufferTime");

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool(CanComboHash, false);
        animator.ResetTrigger(AttackHash);
        animator.SetFloat(JumpBufferHash, _jumpBufferTime);
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float t = stateInfo.normalizedTime;
        bool open = t >= _openTime && t <= _closeTime;
        animator.SetBool(CanComboHash, open);
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool(CanComboHash, false);

        //If attack gets interrupted, disable weapon hitbox
        if (weaponHitbox == null)
        {
            weaponHitbox = animator.GetComponentInChildren<SwordHitbox>();
        }

        // Only force-disable if we are exiting to a non-attack state (Idle, Jump, FreeFall, etc.)
        AnimatorStateInfo currentOrNext = animator.IsInTransition(layerIndex)
            ? animator.GetNextAnimatorStateInfo(layerIndex)
            : animator.GetCurrentAnimatorStateInfo(layerIndex);

        if (weaponHitbox != null && !currentOrNext.IsTag("Attack"))
        {
            weaponHitbox.DisableHitbox();
        }
    }
}
