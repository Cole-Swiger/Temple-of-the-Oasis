using UnityEngine;

public class ScaleMotion : StateMachineBehaviour
{
    [SerializeField] private float _scale = 1f;
    private static readonly int MotionScaleHash = Animator.StringToHash("MotionScale");

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetFloat(MotionScaleHash, _scale);
    }
}
