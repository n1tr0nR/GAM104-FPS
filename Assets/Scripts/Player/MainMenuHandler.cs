using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts.Player
{
    public class MainMenuHandler : MonoBehaviour
    {
        public void LoadGame()
        {
            Time.timeScale = 1.0f;
            SceneManager.LoadScene("Game");
        }

        public void Quit()
        {
            Time.timeScale = 1.0f;
            Application.Quit();
        }
    }
}