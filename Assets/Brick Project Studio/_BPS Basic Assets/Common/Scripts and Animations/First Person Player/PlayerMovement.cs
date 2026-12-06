using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    public CharacterController controller;
    public Animator animator;

    [Header("Movement Settings")]
    public float walkSpeed = 4.5f;
    public float runSpeed = 8.0f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    public float groundedVelocity = -2f;

    private float verticalVelocity;

    private void Awake()
    {
        // Automatically find CharacterController on this object if slot is None
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }

        // Automatically find Animator on Ch07_nonPBR child if slot is None
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (controller == null) return;

        // Ground check and gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedVelocity;
        }
        verticalVelocity += gravity * Time.deltaTime;

        // Read WASD / Arrow keys
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;
        bool isSprinting = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isSprinting ? runSpeed : walkSpeed;

        Vector3 horizontalMove = Vector3.zero;

        if (inputDir.magnitude >= 0.1f)
        {
            // Move relative to camera facing direction
            Transform cam = Camera.main != null ? Camera.main.transform : null;
            Vector3 moveDir;

            if (cam != null)
            {
                Vector3 camForward = cam.forward;
                Vector3 camRight = cam.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDir = (camForward * inputDir.z + camRight * inputDir.x).normalized;
            }
            else
            {
                moveDir = transform.TransformDirection(inputDir);
            }

            horizontalMove = moveDir * currentSpeed;

            // Smoothly turn character toward movement direction
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Combine horizontal movement + gravity
        Vector3 finalVelocity = horizontalMove + Vector3.up * verticalVelocity;
        controller.Move(finalVelocity * Time.deltaTime);

        // Update Animator Speed parameter (0 = Idle, 4.5 = Walk, 8 = Run)
        if (animator != null)
        {
            float animSpeed = inputDir.magnitude >= 0.1f ? currentSpeed : 0f;
            animator.SetFloat("Speed", animSpeed);
        }
    }
}