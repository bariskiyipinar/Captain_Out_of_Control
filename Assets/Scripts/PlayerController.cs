using TMPro;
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
    [SerializeField] private float rayDistance = 1.1f; 
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    [Header("Clock / Toggle Settings")]
    [SerializeField] private Animator timerAnimator;
    [SerializeField] private string timerStateName = "TimerAnimation";
    private bool isInReverseMode = false;
    private int lastCompletedLoop = 0; 

    private AnimationController _animationController;

    [Header("ChestCounts")]
    [SerializeField] private TextMeshProUGUI ChestText;
    public int ChestCount = 0;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        _animationController = GetComponent<AnimationController>();
        targetDirection = transform.rotation;

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        ChestText.text=ChestCount.ToString();
    }

    private void Update()
    {
        if (isDead) return;

        CheckGroundedRaycast();
        HandleMovement();
        HandleJumping();
        HandleTimerToggle(); 
        HandleCombat();
    
    }

    private void CheckGroundedRaycast()
    {
   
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
      
            int currentLoop = Mathf.FloorToInt(stateInfo.normalizedTime);

            if (currentLoop > lastCompletedLoop)
            {
                lastCompletedLoop = currentLoop;
                isInReverseMode = !isInReverseMode; 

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

           
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, out hit, 4f))
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    Enemy enemyScript = hit.collider.GetComponent<Enemy>();
                    if (enemyScript != null)
                    {
                        enemyScript.TakeDamage(25f); 
                    }
                }
            }
            Invoke(nameof(ResetAttack), 0.8f);
        }
    }

  

    private void OnTriggerEnter(Collider other)
    {
       
        if (other.gameObject.CompareTag("Apple"))
        {
            // 1. Can scriptini al
            HealthController health = GetComponent<HealthController>();

            if (health != null)
            {
                // 2. Canı artır
                health.Heal(10f);

                // 3. (Opsiyonel) Yerden alma animasyonunu oynat
                if (_animationController != null)
                    _animationController.SetAnimationState(AnimationState.PickUp);
            }

            // 4. Elma objesini yok et (Eğer tetikleyici child ise parent'ı yok etmek daha mantıklı olabilir)
            // Eğer tag child objesindeyse, tüm elma grubunu yok etmek için:
            if (other.transform.parent != null && other.transform.parent.CompareTag("Apple"))
                Destroy(other.transform.parent.gameObject);
            else
                Destroy(other.gameObject);

            Debug.Log("Elma yendi!");
        }


        if (other.gameObject.CompareTag("Meat"))
        {
            // 1. Can scriptini al
            HealthController health = GetComponent<HealthController>();

            if (health != null)
            {
                // 2. Canı artır
                health.Heal(20f);

                // 3. (Opsiyonel) Yerden alma animasyonunu oynat
                if (_animationController != null)
                    _animationController.SetAnimationState(AnimationState.PickUp);
            }

            // 4. Elma objesini yok et (Eğer tetikleyici child ise parent'ı yok etmek daha mantıklı olabilir)
            // Eğer tag child objesindeyse, tüm elma grubunu yok etmek için:
            if (other.transform.parent != null && other.transform.parent.CompareTag("Meat"))
                Destroy(other.transform.parent.gameObject);
            else
                Destroy(other.gameObject);

            Debug.Log("Et yendi!");
        }

        if (other.gameObject.CompareTag("Chest"))
        {
            if (ChestText != null)
            {
                    
                if (_animationController != null)
                    _animationController.SetAnimationState(AnimationState.PickUp);

                ChestCount++;
                ChestText.text = ChestCount.ToString();
                
            }

          
            if (other.transform.CompareTag("Chest"))
                Destroy(other.transform.gameObject);
            else
                Destroy(other.gameObject);

            Debug.Log("Chest Alındı");
        }
    }
    private void ResetAttack() => isAttacking = false;

    // Raycast'i görselleştirme (Editörde görmeni sağlar)
   
}