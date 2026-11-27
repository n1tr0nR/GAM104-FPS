using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Hud
{
    public class Pause : MonoBehaviour
    {
        public GameObject pauseScreen;
        [HideInInspector] public bool paused;

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                paused = true;
                Time.timeScale = 0;
            }
        }

        public void Unpause()
        {
            paused = false;
            Time.timeScale = 1;
        }

        private void Update()
        {
            pauseScreen.SetActive(paused);
        }
    }
}