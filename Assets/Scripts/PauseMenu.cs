using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace FarmPrototype
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;

        // Encapsulation: pause state is private, changed only through methods
        private bool _isPaused = false;

        private void Start()
        {
            pausePanel.SetActive(false); // hidden on start
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_isPaused)
                    Resume();
                else
                    Pause();
            }
        }

        public void Resume()
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1f; // unfreeze everything
            _isPaused = false;
        }

        public void Quit()
        {
            Time.timeScale = 1f; // always reset before quitting
            Application.Quit();

            // In editor, this won't do anything — so we stop play mode instead
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }

        private void Pause()
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0f; // freeze the game — animals stop mid-walk
            _isPaused = true;
        }
    }
}