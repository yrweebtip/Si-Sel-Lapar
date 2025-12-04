using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public GameObject WinCanvas;
    [Header("--- UI ---")]
    public Text sizeDisplay;

    [Header("--- VISUAL EFFECTS ---")]
    public ParticleSystem acidParticles;

    [Header("--- ANIMATION ---")]
    private Animator anim;
    private SpriteRenderer sr;

    [Header("--- SETTING GERAK ---")]
    public float moveSpeed = 5f;
    public float jumpPower = 7f;

    private Rigidbody2D rb;
    private Vector3 startPosition; // <--- 1. Variabel untuk simpan posisi awal

    [Header("--- SETTING UKURAN ---")]
    public float currentSize = 1f;
    public float minSize = 0.3f;

    [Header("--- SETTING REAKSI ---")]
    public float growthAmount = 0.2f;
    public float acidDamageSpeed = 0.1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        // <--- 2. Simpan posisi saat ini sebagai posisi start
        startPosition = transform.position;

        if (acidParticles != null && acidParticles.isPlaying)
        {
            acidParticles.Stop();
        }

        UpdateSizePhysics();
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        bool isMoving = moveInput != 0;
        if (anim != null) anim.SetBool("IsRunning", isMoving);

        if (moveInput > 0) sr.flipX = false;
        else if (moveInput < 0) sr.flipX = true;

        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            float finalJumpForce = jumpPower * rb.mass;
            rb.AddForce(Vector2.up * finalJumpForce, ForceMode2D.Impulse);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Food"))
        {
            Glucose foodScript = other.GetComponent<Glucose>();
            if (foodScript != null) foodScript.Eaten();
            else Destroy(other.gameObject);

            currentSize += growthAmount;
            UpdateSizePhysics();
        }

        if (other.gameObject.CompareTag("Acid"))
        {
            if (acidParticles != null) acidParticles.Play();
        }

        if (other.gameObject.CompareTag("Finish"))
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex + 1);
        }

        // <--- 3. LOGIKA JATUH KE JURANG
        if (other.gameObject.CompareTag("FallZone"))
        {
            // Kembalikan ke posisi awal
            transform.position = startPosition;

            // PENTING: Matikan kecepatan jatuh (momentum)
            // Kalau tidak, saat respawn player akan langsung meluncur ke bawah lagi
            rb.linearVelocity = Vector2.zero;

            Debug.Log("Jatuh! Reset posisi.");
        }

        if (other.gameObject.CompareTag("Finish"))
        {
            Debug.Log("Level Selesai!");

            // 1. Munculkan Win Panel
            if (WinCanvas != null)
            {
                WinCanvas.SetActive(true);
            }

            // 2. Hentikan Waktu (Opsional, agar player tidak lari ke luar layar)
            Time.timeScale = 0f;

            // CATATAN: Hapus atau comment kode lama yang langsung pindah scene:
            // SceneManager.LoadScene(currentSceneIndex + 1); <--- HAPUS INI
        }
    }

    // ... (Sisa kode OnTriggerStay dan OnTriggerExit sama persis, tidak berubah) ...
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Acid"))
        {
            currentSize -= acidDamageSpeed * Time.deltaTime;
            sr.color = Color.red;
            UpdateSizePhysics();
            if (currentSize <= minSize) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Acid"))
        {
            sr.color = Color.white;
            if (acidParticles != null) acidParticles.Stop();
        }
    }

    void UpdateSizePhysics()
    {
        float displaySize = Mathf.Max(currentSize, 0.1f);
        transform.localScale = new Vector3(displaySize, displaySize, 1);
        rb.mass = displaySize;
        if (sizeDisplay != null) sizeDisplay.text = "Massa: " + displaySize.ToString("F1") + " g";
    }
}