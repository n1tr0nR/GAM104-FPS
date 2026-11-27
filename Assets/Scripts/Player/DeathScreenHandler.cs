using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Weapon;

namespace Player
{
    public class DeathScreenHandler : MonoBehaviour
    {
        public bool dead;
        
        [Header("Variables")]
        public CanvasGroup mainDeathScreen;
        public CanvasGroup deathPanel;
        
        public TextMeshProUGUI deathText;

        private float timeTillPanel;

        private void Start()
        {
            dead = false;
            mainDeathScreen.alpha = 0;
            deathPanel.alpha = 0;
            deathText.alpha = 1;
            deathText.characterSpacing = 0;
            timeTillPanel = 2;
        }

        private void Update()
        {
            mainDeathScreen.interactable = dead;
            mainDeathScreen.blocksRaycasts = dead;

            deathPanel.interactable = dead;
            deathPanel.blocksRaycasts = dead;

            if (!dead) return;
            
            
           Time.timeScale = Mathf.Lerp(Time.timeScale, 0f, 50 * Time.unscaledDeltaTime);
            mainDeathScreen.alpha = Mathf.Lerp(mainDeathScreen.alpha, 1f, 50f * Time.unscaledDeltaTime);
            
            timeTillPanel -= Time.unscaledDeltaTime;

            if (timeTillPanel > 0)
            {
                deathText.alpha = Mathf.Lerp(deathText.alpha, 0, 1f * Time.unscaledDeltaTime);
                deathText.characterSpacing = Mathf.Lerp(deathText.characterSpacing, 20f, 1f * Time.unscaledDeltaTime);
                deathText.color = new Color(1, 0, 0, deathText.alpha);
            }
            else
            {
                deathText.alpha = 0;
                deathPanel.alpha = Mathf.Lerp(deathPanel.alpha, 1f, 10f * Time.unscaledDeltaTime);
            }
        }

        public void Restart()
        {
            PlayerVariables.instance.FadeHandler.type = FadeType.In;
            Time.timeScale = 1f;
            dead = false;
            Invoke(nameof(ReloadScene), 4 * Time.unscaledDeltaTime);
        }

        private void ReloadScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}