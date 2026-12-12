using UnityEngine;

public class SyncWeaponGrip : StateMachineBehaviour
{
    [SerializeField] private string _gripStateName = "Attack 1";
    [SerializeField] private float _blendTime = 0.1f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        int gripLayer = animator.GetLayerIndex("SwordGripFix");
        //Debug.Log($"SyncWeaponGrip | fromLayer={layerIndex} | target={_gripStateName} | gripLayer={gripLayer}");
        if (gripLayer < 0) return;

        animator.CrossFadeInFixedTime(_gripStateName, _blendTime, gripLayer);
    }
}
