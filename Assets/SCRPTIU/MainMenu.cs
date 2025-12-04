using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Fungsi untuk tombol "PLAY"
    public void PlayGame()
    {
        // PENTING: Pastikan waktu berjalan normal (jaga-jaga jika sebelumnya dari pause)
        Time.timeScale = 1f;

        // Ganti "Stage1" dengan nama scene level 1 kamu yang sebenarnya
        SceneManager.LoadScene("GameScene");

        // ATAU: Jika ingin load scene urutan berikutnya di Build Settings
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Fungsi untuk tombol "QUIT" (Bisa dipakai ulang di sini)
    public void QuitGame()
    {
        Debug.Log("Keluar dari Game!");
        Application.Quit();
    }
}