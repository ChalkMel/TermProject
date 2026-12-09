using System.Collections.Generic;
using LevelSystem;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MenuSystems
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button resetButton;
        [SerializeField] private List<LevelConfig> levels;
        [SerializeField] private GameObject setingsMenu;
        [SerializeField] private bool isMainMenu;

        private void Start()
        {
            playButton.onClick.AddListener(Play);
            quitButton.onClick.AddListener(Quit);
            settingsButton.onClick.AddListener(OpenSetting);
            resetButton.onClick.AddListener(Reset);
        }
        private void Play()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        private void Quit()
        {
            Application.Quit();
        }

        public void Reset()
        {
            LevelProgress.ResetAll(levels);
        }
    
        private void OpenSetting()
        {
            setingsMenu.SetActive(true);
        }
    }
}