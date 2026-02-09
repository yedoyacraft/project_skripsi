using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void LoadAboutTutorial()
    {
        SceneManager.LoadScene("tutorial");
    }

    public void LoadAboutStart()
    {
        SceneManager.LoadScene("start");
    }

    public void LoadAboutScene()
    {
        SceneManager.LoadScene("About");
    }

    public void LoadAbout2Scene()
    {
        SceneManager.LoadScene("About2");
    }
    public void LoadSelectCharacter()
    {
        SceneManager.LoadScene("SelectCharacter");
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadPause()
    {
        SceneManager.LoadScene("pause");
    }

    public void ExitGame()
    {
        Debug.Log("Game Keluar");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ================== Tambahan Fitur Pause / Resume ==================
    [Header("UI Pause")]
    public GameObject pausePanel; // Panel berisi 2 tombol: Resume & Main Menu

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        Time.timeScale = 0f; // Freeze game
        isPaused = true;

        if (pausePanel != null)
            pausePanel.SetActive(true); // Munculkan panel
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // Lanjutkan game
        isPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false); // Hilangkan panel
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Pastikan game tidak freeze saat pindah scene
        SceneManager.LoadScene("MainMenu"); // Ganti dengan nama scene utama kamu
    }
}
