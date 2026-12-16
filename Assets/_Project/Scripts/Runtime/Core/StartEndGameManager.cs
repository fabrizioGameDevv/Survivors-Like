using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace MyGame.Core
{
    public class StartEndGameManager : MonoBehaviour
    {
        public static StartEndGameManager Instance { get; private set; }

        [SerializeField] private Button gameOverButton;
        [SerializeField] private Button startGameButton;
        private void Awake() 
        { 
            if(Instance != null && Instance != this)
            { 
                Destroy(this); 
            }
            else
            { 
                Instance = this;
            }
        }

        // Static fields survive scene reloads, so this tells the new scene to skip the start screen
        private static bool skipStartScreen = false;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            if (skipStartScreen)
            {
                skipStartScreen = false;
                Play();
                return;
            }

            Time.timeScale = 0;
            startGameButton.gameObject.SetActive(true);
        }

        public void Play()
        {
            startGameButton.gameObject.SetActive(false);
            Time.timeScale = 1;
        }

        public void GameOver()
        {
            Time.timeScale = 0;
            gameOverButton.gameObject.SetActive(true);
        }

        public void Replay()
        {
            skipStartScreen = true;
            var currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
    }
}
