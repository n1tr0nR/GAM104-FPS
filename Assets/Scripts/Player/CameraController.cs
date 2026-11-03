using UnityEngine;
using UnityEngine.InputSystem;
using Weapon;

namespace Player
{
    public class CameraController : MonoBehaviour
    {
        private Vector2 mouseDelta; /// Delta of the mouse, X = left and right, Y = up and down
        private float yaw;
        private float pitch;

        public void MouseInput(InputAction.CallbackContext context)
        {
            mouseDelta = context.ReadValue<Vector2>();
            pitch -= mouseDelta.y * 0.1F; //Multiply both by 0.1F in order to stop high sensitivity
            yaw += mouseDelta.x * 0.1F; //TODO: Add this as a variable in the inspector
            
            pitch = Mathf.Clamp(pitch, -90, 90); //Clamp to -90 and 90 in order to stop the camera from going upside down
        }

        private void Update()
        {
            var dead = PlayerVariables.instance.deathScreenHandler.dead;
            
            Cursor.lockState = dead ? CursorLockMode.None : CursorLockMode.Locked; //Keep the cursor locked to the center of the screen
            Cursor.visible = dead; //Hide the cursor

            if (dead) return;

            var sin = Mathf.Sin(Time.time * 0.5F) * 0.5F;
            var cos = Mathf.Cos(Time.time * 0.5F) * 0.5F;
            
            PlayerVariables.instance.camCore.localRotation = Quaternion.Euler(pitch + sin, yaw + cos, 0); //Set the rotation of the camera
            
            PlayerVariables.instance.oritentation.localRotation = Quaternion.Euler(0, yaw, 0); //Set the rotation of the orientation object
                                                                                               //attached to the player in order to allow for
                                                                                               //the Motor class to move the player correctly
        }
    }
}
