using UnityEngine;

// Moneda: se atraviesa (Trigger), suma puntos y se destruye (Sesion 5).
public class Collectible : MonoBehaviour
{
    public int points = 1;
    public Sprite frameA;
    public Sprite frameB;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (frameA != null && frameB != null)
            sr.sprite = (Mathf.FloorToInt(Time.time / 0.25f) % 2 == 0) ? frameA : frameB;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(points);
            Destroy(gameObject);
        }
    }
}
