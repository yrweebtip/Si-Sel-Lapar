using UnityEngine;
using UnityEngine.UI; // <--- PENTING: Tambahkan ini untuk akses Text

public class HeavyObstacle : MonoBehaviour
{
    [Header("Setting Obstacle")]
    [Tooltip("Berat minimal untuk mendorong")]
    public float requiredMass = 1.4f;

    [Header("UI Component")]
    public Text massLabel; // <--- Tempat memasukkan objek Text anak tadi

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Kunci posisi awal
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

        // --- LOGIKA UI ---
        // Jika kita sudah memasukkan Text di Inspector, update tulisannya
        if (massLabel != null)
        {
            massLabel.text = requiredMass.ToString("F1") + " µg";
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();

            if (player != null)
            {
                // Cek kekuatan player
                if (player.currentSize >= requiredMass)
                {
                    // Berhasil dorong
                    rb.constraints = RigidbodyConstraints2D.FreezeRotation;

                    // Opsional: Ubah warna teks jadi hijau tanda berhasil
                    if (massLabel != null) massLabel.color = Color.green;
                }
                else
                {
                    // Gagal
                    rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

                    // Opsional: Ubah warna teks jadi merah tanda peringatan
                    if (massLabel != null) massLabel.color = Color.red;
                }
            }
        }
    }
}