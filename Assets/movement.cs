using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Kecepatan karakter
    public Animator animator;   // Animator untuk mengatur animasi
    private Vector2 targetPosition; // Posisi target saat diklik
    private bool isMoving; // Status apakah karakter sedang bergerak

    private void Start()
    {
        // Awal posisi target sama dengan posisi karakter
        targetPosition = transform.position;
        isMoving = false;
    }

    private void Update()
    {
        // Deteksi klik mouse
        if (Input.GetMouseButtonDown(0)) // Klik kiri mouse
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            targetPosition = new Vector2(mousePosition.x, mousePosition.y);
            isMoving = true;
        }

        // Jika karakter harus bergerak
        if (isMoving)
        {
            MoveCharacter();
        }

        // Update Animator Parameter
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        animator.SetFloat("Horizontal", direction.x);
        animator.SetFloat("Vertical", direction.y);
        animator.SetBool("IsWalking", isMoving);
    }

    private void MoveCharacter()
    {
        // Pindahkan karakter menuju target
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        // Cek jika sudah sampai tujuan
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            isMoving = false;
            animator.SetBool("IsWalking", false);
        }
    }
}