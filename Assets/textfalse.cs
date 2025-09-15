using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class textfalse : MonoBehaviour
{
    public GameObject interactText; // Drag panel kuis ke sini di Inspector

    void Start()
    {
        // Menyembunyikan panel saat permainan dimulai
        interactText.SetActive(false);
    }
}