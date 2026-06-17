using UnityEngine;

namespace VoxelCraft
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;
        private Transform camTransform;

        private float walkSpeed;
        private float runSpeed;
        private float jumpForce;
        private float gravity;

        public bool IsMoving { get; private set; }
        public bool IsSprinting { get; private set; }

        void Start()
        {
            controller = GetComponent<CharacterController>();
            camTransform = Camera.main.transform;

            ConfigData config = GameManager.Instance.configData;
            walkSpeed = config.walkSpeed;
            runSpeed = config.runSpeed;
            jumpForce = config.jumpForce;
            gravity = config.gravity;
        }

        void Update()
        {
            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0)
                velocity.y = -2f;

            Vector3 forward = camTransform.forward;
            forward.y = 0;
            forward.Normalize();
            Vector3 right = camTransform.right;
            right.y = 0;
            right.Normalize();

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            Vector3 move = forward * vertical + right * horizontal;
            if (move.magnitude > 1f) move.Normalize();

            IsSprinting = Input.GetKey(KeyCode.LeftShift) && move.magnitude > 0;
            float speed = IsSprinting ? runSpeed : walkSpeed;
            IsMoving = move.magnitude > 0.1f;

            controller.Move(move * speed * Time.deltaTime);

            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
                if (IsSprinting)
                    PlayerStatus.Instance?.OnJump();
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
