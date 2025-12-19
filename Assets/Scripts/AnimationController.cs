using UnityEngine;

public enum AnimationState { Idle, Walking, Jumping, PickUp, Throw, Death }

public class AnimationController : MonoBehaviour
{
    private Animator _animator;

    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int IsIdle = Animator.StringToHash("IsIdle");
    private static readonly int Jumping = Animator.StringToHash("Jumping");
    private static readonly int PickUp = Animator.StringToHash("PickUp");
    private static readonly int Throw = Animator.StringToHash("Throw");
    private static readonly int Death = Animator.StringToHash("Death");

    private void Awake() => _animator = GetComponent<Animator>();

    public void SetAnimationState(AnimationState state)
    {
        switch (state)
        {
            case AnimationState.Idle:
                _animator.SetBool(IsWalking, false);
                _animator.SetBool(IsIdle, true);
                break;
            case AnimationState.Walking:
                _animator.SetBool(IsWalking, true);
                _animator.SetBool(IsIdle, false);
                break;
            case AnimationState.Jumping:
                _animator.SetTrigger(Jumping);
                break;
            case AnimationState.PickUp:
                _animator.SetTrigger(PickUp);
                break;
            case AnimationState.Throw:
                _animator.SetTrigger(Throw);
                break;
            case AnimationState.Death:
                _animator.SetTrigger(Death);
                break;
        }
    }
}