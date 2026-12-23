using UnityEngine;

public class SyncWeaponGrip : StateMachineBehaviour
{
    [SerializeField] private string _gripStateName = "Attack 1";
    //[SerializeField] private float _blendTime = 0.1f;
    [SerializeField] private int _gripStateIndex = 0; // 0 = Neutral, 1 = Attack 1, 2 = Attack 2, 3 = Attack 3
    private static readonly int GripStateHash = Animator.StringToHash("GripState");

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        int gripLayer = animator.GetLayerIndex("SwordGripFix");
        //Debug.Log($"SyncWeaponGrip | fromLayer={layerIndex} | target={_gripStateName} | gripLayer={gripLayer}");
        //Debug.Log($"SyncWeaponGrip | target={_gripStateName} | frame={Time.frameCount} | stateHash={stateInfo.shortNameHash}");
        if (gripLayer < 0) return;

        //animator.CrossFadeInFixedTime(_gripStateName, _blendTime, gripLayer);
        animator.SetInteger(GripStateHash, _gripStateIndex);
    }
}
