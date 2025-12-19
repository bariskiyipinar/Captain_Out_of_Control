using UnityEngine;

public struct animationsparameters
{
    // Performans için parametre isimlerini Hash'e çeviriyoruz
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int IsIdleHash = Animator.StringToHash("IsIdle");
    private static readonly int JumpingTrigger = Animator.StringToHash("Jumping");
    private static readonly int PickUpTrigger = Animator.StringToHash("PickUp");
    private static readonly int ThrowTrigger = Animator.StringToHash("Throw");
    private static readonly int DeathTrigger = Animator.StringToHash("Death");
}







 
