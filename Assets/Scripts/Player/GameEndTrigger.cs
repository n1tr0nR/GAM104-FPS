using UnityEngine;
using UnityEngine.SceneManagement;
using Weapon;

namespace Player
{
    public class GameEndTrigger : MonoBehaviour
    {
        [HideInInspector] public bool gameIsOver;
        public CanvasGroup group;

        private void Update()
        {
            if (!gameIsOver) return;
            
            if (Time.timeScale >= 0.05F) Time.timeScale = Mathf.Lerp(Time.timeScale, 0f, Time.unscaledDeltaTime * 15);
            group.alpha = Mathf.Lerp(group.alpha, 1f, Time.unscaledDeltaTime * 15);
            group.blocksRaycasts = true;
            group.interactable = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) gameIsOver = true;
        }

        public void Restart()
        {
            gameIsOver = false;
            Time.timeScale = 1f;
            PlayerVariables.instance.deathScreenHandler.dead = false;
            PlayerVariables.instance.FadeHandler.type = FadeType.In;
            Invoke(nameof(ReloadScene), 3f);
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        private void ReloadScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}