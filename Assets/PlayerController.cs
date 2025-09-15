using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f; // Kecepatan karakter
    public Animator animator; // Referensi ke Animator

    private Vector2 movement; // Menyimpan input gerakan dari keyboard
    private Rigidbody2D rb; // Referensi ke Rigidbody2D

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Mengambil komponen Rigidbody2D
    }

    void Update()
    {
        // Mendapatkan input dari keyboard (W, A, S, D)
        movement.x = Input.GetAxisRaw("Horizontal"); // Arah horizontal (A/D atau panah kiri/kanan)
        movement.y = Input.GetAxisRaw("Vertical"); // Arah vertikal (W/S atau panah atas/bawah)

        // Memastikan animasi sesuai arah gerakan
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        // Gerakkan karakter menggunakan Rigidbody2D
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void UpdateAnimation()
    {
        if (movement != Vector2.zero)
        {
            // Menyimpan arah gerakan untuk animasi
            animator.SetFloat("Horizontal", movement.x);
            animator.SetFloat("Vertical", movement.y);
            animator.SetBool("IsWalking", true);
        }
        else
        {
            // Jika tidak bergerak, set ke animasi idle
            animator.SetBool("IsWalking", false);
        }
    }
}
