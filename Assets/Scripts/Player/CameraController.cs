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

        public GameEndTrigger gameEnd;
        public float sensitivity = 0.1F;

        public void MouseInput(InputAction.CallbackContext context)
        {
            mouseDelta += context.ReadValue<Vector2>();
        }

        private void Update()
        {
            var dead = PlayerVariables.instance.deathScreenHandler.dead;

            if (dead || gameEnd.gameIsOver || PlayerVariables.instance.pause.paused)
            {
                mouseDelta = Vector2.zero;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                return;
            }
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            yaw += mouseDelta.x * sensitivity;
            pitch -= mouseDelta.y * sensitivity;

            mouseDelta = Vector2.zero;

            pitch = Mathf.Clamp(pitch, -90, 90);

            var sin = Mathf.Sin(Time.time * 0.5F) * 0.5F;
            var cos = Mathf.Cos(Time.time * 0.5F) * 0.5F;

            PlayerVariables.instance.camCore.localRotation = Quaternion.Euler(pitch + sin, yaw + cos, 0);
            PlayerVariables.instance.oritentation.localRotation = Quaternion.Euler(0, yaw, 0);
        }
    }
}