using System.Collections;
using UnityEngine;

public class Glucose : MonoBehaviour
{
    [Header("Setting")]
    public float respawnTime = 5f; // Waktu tunggu spawn (5 detik)

    private SpriteRenderer sr;
    private Collider2D col;

    void Start()
    {
        // Ambil komponen visual dan fisik otomatis
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    // Fungsi ini akan dipanggil oleh Player saat dimakan
    public void Eaten()
    {
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        // 1. SEMBUNYI
        // Matikan visual biar terlihat hilang
        sr.enabled = false;
        // Matikan collider biar tidak bisa dimakan lagi saat menghilang
        col.enabled = false;

        Debug.Log("Glukosa dimakan, menunggu respawn...");

        // 2. TUNGGU
        yield return new WaitForSeconds(respawnTime);

        // 3. MUNCUL LAGI
        sr.enabled = true;
        col.enabled = true;

        // Efek visual kecil (opsional) biar terlihat "pop"
        transform.localScale = Vector3.zero;
        float timer = 0;
        while (timer < 1f)
        {
            timer += Time.deltaTime * 5;
            transform.localScale = Vector3.one * timer;
            yield return null;
        }
        transform.localScale = Vector3.one;

        Debug.Log("Glukosa muncul kembali!");
    }
}