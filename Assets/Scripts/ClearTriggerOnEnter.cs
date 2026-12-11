using UnityEngine;

public class ClearTriggerOnEnter : StateMachineBehaviour
{
    [SerializeField] private string _triggerName = "Attack";

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger(_triggerName);
    }
}

