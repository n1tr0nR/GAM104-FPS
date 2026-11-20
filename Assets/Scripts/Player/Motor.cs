using UnityEngine;
using UnityEngine.InputSystem;
using Weapon;

namespace Player
{
    /// <summary>
    /// Controls the base movement for the player
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class Motor : MonoBehaviour
    {
        private Vector2 movementInput; ///X = A/D input, Y = W/S input
        public CharacterController controller;
        private Vector3 velocity; ///The actual force applied to the player

        ///Public accessors for other classes
        public Vector3 MovementVelocity => velocity;
        public Vector2 Input => movementInput;

        private Vector3 lastStepPosition; /// Position to determine the distance when seeing if a step sound should play.

        private float currentSpeed; /// The speed used in the final movement, edited by the acceleration
         
        private void Awake()
        {
            controller = gameObject.GetComponent<CharacterController>(); 
            // Assign the controller on awake, the controller should be 
            // attached to the gameObject

            lastStepPosition = transform.position;
        }

        public void MoveInput(InputAction.CallbackContext ctx)
        {
            // Set the input value from the InputAction
            movementInput = ctx.ReadValue<Vector2>();
        }

        public void JumpInput(InputAction.CallbackContext ctx)
        {
            // SET the velocity to 12, the jump height. TODO: Add this as a variable I can edit in the inspector
            // Make sure its = and not +=
            if (ctx.performed) velocity.y = 12;
        }

        public void AddImpulse(Vector3 vector3)
        {
            velocity += vector3;
        }

        private void Update()
        {
            var currentPosition = transform.position;
            if (Vector3.Distance(lastStepPosition, currentPosition) >= PlayerVariables.instance.distanceBetweenSteps)
            {
                lastStepPosition = currentPosition;
                PlayerVariables.instance.stepChunk.Play(transform.position);
            }
            
            // Movement Forward/Back and Left/Right
            var cam = PlayerVariables.instance.camCore;
            var forward = PlayerVariables.instance.oritentation.rotation * Vector3.forward; //Calculate the rotation direction from the orientation
            var right = cam.rotation * Vector3.right;

            var dir = right * movementInput.x + forward * movementInput.y; //Multiply the rotation and the movement input together
            if (dir.sqrMagnitude > 1.0F) dir.Normalize(); //Normalize it, so that moving diagonally is the same speed as normal

            var moving = movementInput.magnitude != 0;
            currentSpeed = Mathf.Lerp(currentSpeed, moving ? 1 : 0, moving ? 50 : 5);
            
            var desired = dir * (currentSpeed * 0.75F); //5 = Movement speed. TODO: Add this as a variable I can edit in the inspector
            velocity.x += desired.x;
            velocity.z += desired.z;
            
            //Jumping and gravity handling
            if (controller.isGrounded)
            {
                if (velocity.y < 0.0F) velocity.y = -3; 
                // When grounded, set the velocity to -3, just so when walking off a
                // ledge doesn't launch you down instantly
            }
            else
            {
                // Move the velocity downwards while in the air, mimicking gravity.
                // Obviously normal gravity is 9.18F, but without a higher number it becomes
                // floaty
                velocity.y -= 25.0F * Time.deltaTime;
                velocity.y = Mathf.Max(velocity.y, -50); //Terminal Velocity TODO: Add  this as a variable I can edit in the inspector
            }
            
            var flags = controller.Move(velocity * Time.deltaTime); //Move the CharacterController
            if ((flags & CollisionFlags.Above) != 0 && velocity.y > 0.0F) velocity.y = 0.0F; //Collision checks, to make sure the controller doesn't
            if ((flags & CollisionFlags.Below) != 0 && velocity.y < 0.0F) velocity.y = -3; //  Clip through any surface, vertical or below

            velocity.x *= 0.9F;
            velocity.z *= 0.9F;
        }
    }
}