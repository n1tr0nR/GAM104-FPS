using UnityEngine;
using UnityEngine.InputSystem;
using Weapon;

namespace Player
{
    public class CameraController : MonoBehaviour
    {
        private Vector2 mouseDelta;
        private float yaw;
        private float pitch;

        public void MouseInput(InputAction.CallbackContext context)
        {
            mouseDelta = context.ReadValue<Vector2>();
            pitch -= mouseDelta.y * 0.1F;
            yaw += mouseDelta.x * 0.1F;

            pitch = Mathf.Clamp(pitch, -90, 90);
        }

        private void Update()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
            PlayerVariables.instance.camCore.localRotation = Quaternion.Euler(pitch, yaw, 0);
            PlayerVariables.instance.oritentation.localRotation = Quaternion.Euler(0, yaw, 0);
        }
    }
}
