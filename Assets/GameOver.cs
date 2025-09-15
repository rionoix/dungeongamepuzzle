using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public AudioSource bgmSource; // Tambahkan referensi AudioSource untuk BGM

    // Fungsi untuk memulai permainan kembali
    public void TryAgain()
    {
        StopBGM(); // Hentikan BGM sebelum berpindah scene
        SceneManager.LoadScene("GameScene"); // Ganti "GameScene" dengan nama scene gameplay Anda
    }

    // Fungsi untuk kembali ke menu utama
    public void MainMenu()
    {
        StopBGM(); // Hentikan BGM sebelum berpindah scene
        SceneManager.LoadScene("SampleScene"); // Ganti "SampleScene" dengan nama scene menu utama Anda
    }

    // Fungsi untuk menghentikan BGM
    private void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
    }
}
