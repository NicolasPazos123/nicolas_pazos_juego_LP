using UnityEngine;

// Bandera de meta: al tocarla, el jugador gana.
public class Goal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.Win();
    }
}
