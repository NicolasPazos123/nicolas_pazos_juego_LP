using UnityEngine;

// Detecta choques con obstaculos y caidas al vacio (Sesion 4).
public class PlayerCollision : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Obstacle>() != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    void Update()
    {
        // Si cae por un hueco, pierde
        if (transform.position.y < -10f)
            GameManager.Instance.GameOver();
    }
}
