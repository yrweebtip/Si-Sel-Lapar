using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;
    [Range(1, 10)] public float smoothFactor = 5f; // Kecepatan kamera mengikuti

    private void LateUpdate()
    {
        // Tentukan posisi tujuan
        Vector3 targetPosition = new Vector3(
            player.position.x + offset.x,
            player.position.y + offset.y,
            transform.position.z
        );

        // Gerakkan kamera secara perlahan dari posisi sekarang ke posisi tujuan
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothFactor * Time.deltaTime);
    }
}
