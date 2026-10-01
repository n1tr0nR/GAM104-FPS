using UnityEngine;
using UnityEngine.InputSystem;
using Weapon;

namespace Player
{
    public class Motor : MonoBehaviour
    {
        private Vector2 movementInput;
        public CharacterController controller;
        private Vector3 velocity;

        public Vector3 MovementVelocity => velocity;
        public Vector2 Input => movementInput;

        private void Awake()
        {
            controller = gameObject.GetComponent<CharacterController>();
        }

        public void MoveInput(InputAction.CallbackContext ctx)
        {
            movementInput = ctx.ReadValue<Vector2>();
        }

        public void JumpInput(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) velocity.y = 12;
        }

        private void Update()
        {
            //Movement Forward/Back and Left/Right
            var cam = PlayerVariables.instance.camCore;
            var forward = PlayerVariables.instance.oritentation.rotation * Vector3.forward;
            var right = cam.rotation * Vector3.right;

            var dir = right * movementInput.x + forward * movementInput.y;
            if (dir.sqrMagnitude > 1.0F) dir.Normalize();

            var desired = dir * 8;
            velocity.x = desired.x;
            velocity.z = desired.z;
            
            //Jumping and gravity handling
            if (controller.isGrounded)
            {
                if (velocity.y < 0.0F) velocity.y = -3;
            }
            else
            {
                velocity.y -= 25.0F * Time.deltaTime;
                velocity.y = Mathf.Max(velocity.y, -50);
            }
            
            var flags = controller.Move(velocity * Time.deltaTime);
            if ((flags & CollisionFlags.Above) != 0 && velocity.y > 0.0F) velocity.y = 0.0F;
            if ((flags & CollisionFlags.Below) != 0 && velocity.y < 0.0F) velocity.y = -3;
        }
    }
}