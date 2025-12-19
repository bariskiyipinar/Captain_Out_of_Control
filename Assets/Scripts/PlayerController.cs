using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    [SerializeField] private float jumpForce = 8f;
    private Rigidbody rb;
    private Quaternion targetDirection;

    [Header("Status")]
    public bool isAttacking = false;
    public bool isDead = false;
    private bool isWalking = false;

    [Header("Raycast Ground Check")]
    [SerializeField] private float rayDistance = 1.1f; // Karakterin merkezinden yere olan mesafe (Boyuna göre ayarla)
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    [Header("Clock / Toggle Settings")]
    [SerializeField] private Animator timerAnimator;
    [SerializeField] private string timerStateName = "TimerAnimation";
    private bool isInReverseMode = false;
    private int lastCompletedLoop = 0; // Kaçıncı döngünün bittiğini takip eder

    private AnimationController _animationController;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        _animationController = GetComponent<AnimationController>();
        targetDirection = transform.rotation;

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        if (isDead) return;

        CheckGroundedRaycast();
        HandleMovement();
        HandleJumping();
        HandleTimerToggle(); // Modu değiştiren yeni mantık
        HandleCombat();
        HandleInteraction();
    }

    private void CheckGroundedRaycast()
    {
        // Karakterin ayaklarının altını Raycast ile kontrol eder
        // Işını 0.1 birim yukarıdan başlatıyoruz ki zeminle iç içe geçince hata vermesin
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, rayDistance, groundLayer);
    }

    private void HandleMovement()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");

        if (isInReverseMode)
        {
            inputX *= -1f;
            inputZ *= -1f;
        }

        Vector3 moveDirection = new Vector3(inputX, 0, inputZ).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            rb.MovePosition(transform.position + moveDirection * speed * Time.deltaTime);
            targetDirection = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetDirection, 720f * Time.deltaTime);

            if (!isWalking)
            {
                isWalking = true;
                _animationController.SetAnimationState(AnimationState.Walking);
            }
        }
        else if (isWalking)
        {
            isWalking = false;
            _animationController.SetAnimationState(AnimationState.Idle);
        }
    }

    private void HandleJumping()
    {
        // Q'ya basıldığında ve Raycast yere değiyorsa (Gizmo yeşilse)
        if (Input.GetKeyDown(KeyCode.Q) && isGrounded)
        {
            isWalking = false;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            _animationController.SetAnimationState(AnimationState.Jumping);
        }
    }

    private void HandleTimerToggle()
    {
        if (timerAnimator == null) return;

        AnimatorStateInfo stateInfo = timerAnimator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(timerStateName))
        {
            // normalizedTime'ın tam sayı kısmı kaçıncı döngünün bittiğini söyler
            // Örn: 1.0 olunca 1 döngü bitti, 2.0 olunca 2 döngü bitti.
            int currentLoop = Mathf.FloorToInt(stateInfo.normalizedTime);

            if (currentLoop > lastCompletedLoop)
            {
                lastCompletedLoop = currentLoop;
                isInReverseMode = !isInReverseMode; // DURUMU TERSİNE ÇEVİR (Toggle)

                Debug.Log(isInReverseMode ? "<color=red>MOD: TERS</color>" : "<color=green>MOD: NORMAL</color>");
            }
        }
    }

    private void HandleCombat()
    {
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            isAttacking = true;
            _animationController.SetAnimationState(AnimationState.Throw);
            Invoke(nameof(ResetAttack), 0.8f);
        }
    }

    private void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
            _animationController.SetAnimationState(AnimationState.PickUp);
    }

    private void ResetAttack() => isAttacking = false;

    // Raycast'i görselleştirme (Editörde görmeni sağlar)
   
}