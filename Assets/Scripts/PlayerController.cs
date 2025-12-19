using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("CharacterController")]
    private Rigidbody rb;
    [SerializeField] private float speed;

    [Header("Direction")]
    private Quaternion targetDirection; // Hedef y�n (d�nme)

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Ba�lang��ta karakterin y�n�
        targetDirection = transform.rotation;
    }

    private void Update()
    {
        Movement();
        PlayerDirection();
    }

    void Movement()
    {
        // Kullan�c� giri�ini al
        float MoveX = Input.GetAxis("Horizontal");
        float MoveY = Input.GetAxis("Vertical");

        // Hareket y�n�n� olu�tur
        Vector3 movement = new Vector3(MoveX, 0, MoveY);
        Vector3 movementDirection = movement.normalized; // Hareket y�n� normalize edilir

        // E�er bir hareket varsa, h�z ile y�n verilir
        if (movementDirection.magnitude > 0)
        {
            rb.linearVelocity = movementDirection * speed;
        }
        else
        {
            rb.linearVelocity = Vector3.zero; // Hareket yoksa h�z s�f�rlan�r
        }
    }

    void PlayerDirection()
    {
        // Hareket y�n�n� belirle
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Hareket y�n�, karakterin "forward" y�n�n� belirleyecek
        if (moveX != 0 || moveY != 0)
        {
            Vector3 movementDirection = new Vector3(moveX, 0, moveY);
            targetDirection = Quaternion.LookRotation(movementDirection); // Y�n� belirle
        }

        // Yava��a d�n�� (smooth rotation)
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetDirection, 360f * Time.deltaTime);
    }
}
