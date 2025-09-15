using UnityEngine;

public class quizfalse : MonoBehaviour
{
    public GameObject quizPanel; // Drag panel kuis ke sini di Inspector

    void Start()
    {
        // Menyembunyikan panel saat permainan dimulai
        quizPanel.SetActive(false);
    }
}