using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    public AudioSource bgmSource; // Drag AudioSource dari GameObject ke sini via Inspector

    private void Start()
    {
        // Memastikan BGM mulai diputar
        if (bgmSource != null && !bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    // Fungsi untuk memulai permainan
    public void StartGame()
    {
        // Hentikan BGM sebelum memuat scene baru
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }

        SceneManager.LoadScene("GameScene"); // Ganti "GameScene" dengan nama scene gameplay Anda
    }

    // Fungsi untuk keluar dari permainan
    public void ExitGame()
    {
        // Hentikan BGM sebelum keluar
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }

        Application.Quit();
        Debug.Log("Game exited");
    }
}
