using UnityEngine;
using UnityEngine.SceneManagement;

// El "arbitro" del juego: puntaje, Game Over, victoria y reinicio (Sesiones 4 y 5).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalCoins;
    private int score = 0;
    private bool gameOver;
    private bool won;
    private GUIStyle big, small;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    public void GameOver()
    {
        if (gameOver || won) return;
        gameOver = true;
        Time.timeScale = 0f; // pausa el juego
    }

    public void Win()
    {
        if (gameOver || won) return;
        won = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Update()
    {
        if ((gameOver || won) && InputHelper.RestartPressed())
            RestartGame();
    }

    // HUD y pantallas finales
    void OnGUI()
    {
        if (big == null)
        {
            big = new GUIStyle(GUI.skin.label) { fontSize = 48, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            small = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
            big.normal.textColor = Color.white;
            small.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(20, 15, 400, 40), "Monedas: " + score + " / " + totalCoins, small);

        if (gameOver || won)
        {
            float w = Screen.width, h = Screen.height;
            GUI.Box(new Rect(0, 0, w, h), "");
            GUI.Box(new Rect(0, 0, w, h), "");
            GUI.Label(new Rect(0, h / 2 - 110, w, 70), won ? "¡GANASTE!" : "GAME OVER", big);
            GUI.Label(new Rect(0, h / 2 - 45, w, 40), "Monedas: " + score + " / " + totalCoins,
                new GUIStyle(small) { alignment = TextAnchor.MiddleCenter });
            var btn = new GUIStyle(GUI.skin.button) { fontSize = 26 };
            if (GUI.Button(new Rect(w / 2 - 110, h / 2 + 15, 220, 60), "Reiniciar", btn))
                RestartGame();
        }
    }
}
