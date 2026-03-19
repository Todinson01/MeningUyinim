using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float crouchSpeed = 2f;
    public float jumpForce = 5f;
    public Animator cholAnim;
    
    private Rigidbody rb;
    private CapsuleCollider col;
    private bool isGrounded;
    private bool isCrouching = false; // Holatni saqlash uchun

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        bool isMoving = (moveX != 0 || moveZ != 0);

        // 1. O'tirishni aniq boshqarish (L-Ctrl)
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching; // Holatni o'zgartiramiz
            
            cholAnim.SetBool("isCrouching", isCrouching);

            if (isCrouching)
            {
                col.height = 1.2f;
                col.center = new Vector3(0, 0.6f, 0);
            }
            else
            {
                col.height = 2.0f;
                col.center = new Vector3(0, 1.0f, 0);
            }
        }

        // 2. Animatsiyalar
        cholAnim.SetBool("isWalking", isMoving);

        // 3. Harakat
        float currentSpeed = isCrouching ? crouchSpeed : walkSpeed;
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        
        // Kamera chayqalishini kamaytirish uchun Velocity-ni aniq beramiz
        rb.linearVelocity = new Vector3(move.x * currentSpeed, rb.linearVelocity.y, move.z * currentSpeed);

        // 4. Sakrash
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isCrouching)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }
}