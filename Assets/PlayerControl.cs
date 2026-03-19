using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float mouseSensitivity = 150f;
    public Animator cholAnim;
    public Transform headBone;
    public Transform mainCamera;

    private CharacterController controller;
    private float xRotation = 0f;
    private bool isCrouching = false;
    private float gravity = -9.81f; // Yerga tortish kuchi
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Kamera aylanishi
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        mainCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 2. Harakat va Gravitatsiya (Yerga tortish)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * walkSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 3. O'tirish
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
            cholAnim.SetBool("isCrouching", isCrouching);
            controller.height = isCrouching ? 1.2f : 2.0f;
            controller.center = new Vector3(0, isCrouching ? 0.6f : 1.0f, 0);
        }
        
        cholAnim.SetBool("isWalking", move.magnitude > 0.1f);
    }

    void LateUpdate()
    {
        // Kamerani har doim bosh bilan birga tutish
        if (headBone != null) mainCamera.position = headBone.position;
    }
}