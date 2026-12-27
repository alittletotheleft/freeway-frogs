using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [Space]
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject upgradesUI;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text wavesText;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TMP_Text wavesDefeatedText;
    [SerializeField] private TMP_Text frogsKilledText;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject settingsPanelUI; 
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Wave Announcement Flash")]
    [SerializeField] private TMP_Text waveBannerText;
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float displayDuration = 1.0f;
    [SerializeField] private float fadeOutDuration = 0.4f;

    private Coroutine waveBannerRoutine;

    private void Start()
    {
        if (waveBannerText != null)
            waveBannerText.gameObject.SetActive(false);

        pauseMenuUI.SetActive(false);
        settingsPanelUI.SetActive(false);
    }

    private void Update()
    {
        // 1. Check for Pause Input (Escape key)
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Only allow pausing if the game is running and not game over
            if (gameState.IsGameRunning && !gameState.IsGameOver)
            {
                // If settings panel is open inside pause menu, back out of settings first
                if (settingsPanelUI != null && settingsPanelUI.activeSelf)
                {
                    settingsPanelUI.SetActive(false);
                    pauseMenuUI.SetActive(true);
                }
                else
                {
                    TogglePause();
                }
            }
        }

        // 2. Handle Game Over UI
        if (gameOverUI.activeSelf != gameState.IsGameOver)
        {
            gameOverUI.SetActive(gameState.IsGameOver);
            if (gameState.IsGameOver)
            {
                // Ensure pause menu is closed if player died
                if (pauseMenuUI != null && pauseMenuUI.activeSelf)
                    pauseMenuUI.SetActive(false);

                wavesDefeatedText.SetText("Waves Defeated: {0}", Mathf.Max(0, gameState.Waves - 1));
                frogsKilledText.SetText("Frogs Squashed: {0}", gameState.FrogsKilled);
            }
        }
        
        // 3. Update HUD
        if (gameState.IsGameRunning)
        {
            if (!gameUI.activeSelf)
                gameUI.SetActive(true);
            healthSlider.value = gameState.Health;
            healthSlider.maxValue = gameState.MaxHealth;
            moneyText.SetText("{0}", gameState.Money);
            wavesText.SetText("{0}", gameState.Waves);
            
            if (gameState.State == State.Upgrades)
            {
                if (!upgradesUI.activeSelf)
                    upgradesUI.SetActive(true);
            }
            else
            {
                if (upgradesUI.activeSelf)
                    upgradesUI.SetActive(false);
            }
        }
        else
        {
            if (gameUI.activeSelf)
                gameUI.SetActive(false);
        }
    }
    
    public void TogglePause()
    {
        if (gameState.IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        gameState.IsPaused = true;
        Time.timeScale = 0f;

        pauseMenuUI.SetActive(true);
    }

    public void ResumeGame()
    {
        gameState.IsPaused = false;
        Time.timeScale = 1f;

        pauseMenuUI.SetActive(false);
        settingsPanelUI.SetActive(false);
    }

    public void OpenSettings()
    {
        pauseMenuUI.SetActive(false);

        settingsPanelUI.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanelUI.SetActive(false);
        pauseMenuUI.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // --- Wave Banner ---

    public void ShowWaveBanner(int waveNumber)
    {
        if (waveBannerText == null) return;

        if (waveBannerRoutine != null)
            StopCoroutine(waveBannerRoutine);

        waveBannerRoutine = StartCoroutine(FlashWaveBannerRoutine(waveNumber));
    }

    private IEnumerator FlashWaveBannerRoutine(int waveNumber)
    {
        waveBannerText.SetText("WAVE {0}", waveNumber);
        waveBannerText.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            waveBannerText.alpha = Mathf.Clamp01(elapsed / fadeInDuration);
            yield return null;
        }
        waveBannerText.alpha = 1f;

        yield return new WaitForSecondsRealtime(displayDuration);

        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            waveBannerText.alpha = Mathf.Clamp01(1f - (elapsed / fadeOutDuration));
            yield return null;
        }

        waveBannerText.alpha = 0f;
        waveBannerText.gameObject.SetActive(false);
        waveBannerRoutine = null;
    }
}