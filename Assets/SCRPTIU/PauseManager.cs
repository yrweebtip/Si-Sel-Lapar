using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject pauseMenuUI; // Masukkan Panel Pause di sini

    // Variable untuk cek status
    public static bool GameIsPaused = false;

    void Update()
    {
        // Jika tombol ESC ditekan
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        // 1. Matikan Panel UI
        pauseMenuUI.SetActive(false);

        // 2. Jalankan waktu kembali (Normal speed)
        Time.timeScale = 1f;

        // 3. Update status
        GameIsPaused = false;
    }

    void Pause()
    {
        // 1. Nyalakan Panel UI
        pauseMenuUI.SetActive(true);

        // 2. Hentikan waktu (Freeze)
        Time.timeScale = 0f;

        // 3. Update status
        GameIsPaused = true;
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f; // PENTING: Waktu harus normal sebelum pindah scene
        GameIsPaused = false;
        SceneManager.LoadScene("MainMenu"); // Ganti dengan nama scene menu kamu
    }

    public void QuitGame()
    {
        Debug.Log("Keluar Game!");
        Application.Quit();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // PENTING: Waktu harus normal sebelum pindah scene
        GameIsPaused = false;
        SceneManager.LoadScene("GameScene"); // Ganti dengan nama scene menu kamu
    }
}