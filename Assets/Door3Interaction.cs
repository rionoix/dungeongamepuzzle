using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Door3nteraction : MonoBehaviour
{
    public TMP_InputField answerInputField;
    public TMP_Text feedbackText;
    public GameObject quizPanel; // Panel kuis
    public GameObject interactText; // Objek teks "Press E to interact"
    public AudioSource bgmSource; // Tambahkan AudioSource untuk BGM
    private bool isNearDoor = false; // Status apakah pemain dekat dengan pintu

    void Start()
    {
        // Pastikan teks tidak terlihat di awal permainan
        interactText.SetActive(false);
        quizPanel.SetActive(false);
        feedbackText.gameObject.SetActive(false); // Sembunyikan umpan balik di awal
    }

    void Update()
    {
        // Jika pemain dekat dengan pintu dan menekan "E", tampilkan panel kuis
        if (isNearDoor && Input.GetKeyDown(KeyCode.E))
        {
            quizPanel.SetActive(true);
            interactText.SetActive(false); // Sembunyikan teks
            Time.timeScale = 0f; // Pause game saat kuis muncul
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Deteksi pemain
        {
            isNearDoor = true;
            interactText.SetActive(true); // Tampilkan teks saat pemain mendekat pintu
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Ketika pemain menjauh
        {
            isNearDoor = false;
            interactText.SetActive(false); // Sembunyikan teks saat pemain menjauh
        }
    }

    public void SubmitAnswer()
    {
        string playerAnswer = answerInputField.text;
        string correctAnswer = "gatau";

        Debug.Log("SubmitAnswer called. Player Answer: " + playerAnswer);

        if (playerAnswer.Trim() == correctAnswer)
        {
            feedbackText.text = "Jawaban Benar!";
            feedbackText.color = Color.green;
            StartCoroutine(ShowFeedbackAndProceed(true));
        }
        else
        {
            feedbackText.text = "Jawaban Salah!";
            feedbackText.color = Color.red;
            StartCoroutine(ShowFeedbackAndProceed(false));
        }

        feedbackText.gameObject.SetActive(true);
    }

    private IEnumerator ShowFeedbackAndProceed(bool isCorrect)
    {
        Debug.Log("Coroutine started. Waiting to proceed...");
        yield return new WaitForSecondsRealtime(2f); // Tunggu 2 detik menggunakan waktu real

        quizPanel.SetActive(false);
        Time.timeScale = 1f; // Resume game

        Debug.Log("Time resumed. Proceeding to next scene...");
        // Hentikan BGM sebelum berpindah scene
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }

        if (isCorrect)
        {
            Debug.Log("Loading next scene...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            Debug.Log("Loading GameOver scene...");
            SceneManager.LoadScene("GameOver");
        }
    }
}

