using UnityEngine;
using UnityEngine.SceneManagement;

// Arma el nivel completo al iniciar: suelo, plataformas, monedas,
// pinchos, bandera de meta, personaje, camara y GameManager.
public class LevelBuilder : MonoBehaviour
{
    Sprite grass, dirt, spike, flag, coinA, coinB;
    Sprite pIdle, pWalk1, pWalk2, pJump;
    int coinCount;

    // Si la escena no trae un LevelBuilder, se crea uno solo
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (s, m) =>
        {
            if (FindAnyObjectByType<LevelBuilder>() == null)
                new GameObject("Nivel").AddComponent<LevelBuilder>();
        };
    }

    static Sprite Load(string name) => Resources.Load<Sprite>("Sprites/" + name);

    void Awake()
    {
        grass = Load("tile_0002"); dirt = Load("tile_0122"); spike = Load("tile_0068");
        flag = Load("tile_0111"); coinA = Load("tile_0151"); coinB = Load("tile_0152");
        pIdle = Load("player_idle"); pWalk1 = Load("player_walk1");
        pWalk2 = Load("player_walk2"); pJump = Load("player_jump");

        var gm = new GameObject("GameManager").AddComponent<GameManager>();

        // Suelo (con huecos para saltar)
        Ground(-10, 15); Ground(18, 32); Ground(35, 50); Ground(53, 72);

        // Plataformas
        Platform(6, 9, -1); Platform(24, 27, -1); Platform(40, 44, -1); Platform(58, 61, -1);

        // Pinchos (obstaculos)
        foreach (float x in new float[] { 10, 21, 29, 38, 46, 56, 64 }) Spike(x);

        // Monedas
        float[,] coins = {
            {2,-1},{4,-1},{7,0.5f},{8,0.5f},{12,-1},{16.5f,0},{20,-1},{25,0.5f},{26,0.5f},{31,-1},
            {33.5f,0},{37,-1},{41,0.5f},{43,0.5f},{48,-1},{51.5f,0},{55,-1},{59,0.5f},{60,0.5f},{66,-1}
        };
        for (int i = 0; i < coins.GetLength(0); i++) Coin(coins[i, 0], coins[i, 1]);
        gm.totalCoins = coinCount;

        // Bandera de meta
        var goal = MakeSprite("Meta", flag, new Vector2(70, -1.5f), 3);
        goal.transform.localScale = new Vector3(2, 2, 1);
        var gcol = goal.AddComponent<BoxCollider2D>(); gcol.isTrigger = true;
        goal.AddComponent<Goal>();

        // Pared invisible a la izquierda
        var wall = new GameObject("ParedIzquierda");
        wall.transform.position = new Vector3(-10.5f, 0, 0);
        wall.AddComponent<BoxCollider2D>().size = new Vector2(1, 30);

        // Personaje
        var player = MakeSprite("Jugador", pIdle, new Vector2(-5, 0), 10);
        player.tag = "Player";
        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var pcol = player.AddComponent<BoxCollider2D>();
        pcol.size = new Vector2(0.5f, 0.95f);
        pcol.offset = new Vector2(0, -0.07f);
        pcol.sharedMaterial = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f };
        var pm = player.AddComponent<PlayerMovement>();
        pm.idleSprite = pIdle; pm.walk1Sprite = pWalk1; pm.walk2Sprite = pWalk2; pm.jumpSprite = pJump;
        player.AddComponent<PlayerCollision>();

        // Camara
        var cam = Camera.main;
        if (cam == null)
        {
            var c = new GameObject("Main Camera");
            c.tag = "MainCamera";
            cam = c.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 5.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.53f, 0.81f, 0.98f);
        var follow = cam.gameObject.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.minX = -0.5f;
        follow.fixedY = 1f;
    }

    GameObject MakeSprite(string name, Sprite s, Vector2 pos, int order)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = order;
        return go;
    }

    void Ground(int x1, int x2)
    {
        var parent = new GameObject("Suelo");
        for (int x = x1; x <= x2; x++)
        {
            MakeSprite("Pasto", grass, new Vector2(x, -3), 1).transform.parent = parent.transform;
            MakeSprite("Tierra", dirt, new Vector2(x, -4), 1).transform.parent = parent.transform;
            MakeSprite("Tierra", dirt, new Vector2(x, -5), 1).transform.parent = parent.transform;
        }
        var col = parent.AddComponent<BoxCollider2D>();
        col.size = new Vector2(x2 - x1 + 1, 3);
        col.offset = new Vector2((x1 + x2) / 2f, -4);
    }

    void Platform(int x1, int x2, float y)
    {
        var parent = new GameObject("Plataforma");
        for (int x = x1; x <= x2; x++)
            MakeSprite("Pasto", grass, new Vector2(x, y), 1).transform.parent = parent.transform;
        var col = parent.AddComponent<BoxCollider2D>();
        col.size = new Vector2(x2 - x1 + 1, 1);
        col.offset = new Vector2((x1 + x2) / 2f, y);
    }

    void Spike(float x)
    {
        var go = MakeSprite("Pincho", spike, new Vector2(x, -2), 2);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.45f);
        col.offset = new Vector2(0, -0.27f);
        go.AddComponent<Obstacle>();
    }

    void Coin(float x, float y)
    {
        var go = MakeSprite("Moneda", coinA, new Vector2(x, y), 2);
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;
        var c = go.AddComponent<Collectible>();
        c.frameA = coinA; c.frameB = coinB;
        coinCount++;
    }
}
