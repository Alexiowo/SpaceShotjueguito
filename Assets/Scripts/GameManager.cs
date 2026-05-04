using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
public class GameManager : MonoBehaviour
{
    // ── Singleton ──────────────────────────────────────
    public static GameManager Instance { get; private set; }
    [Header("Configuración")]
    [SerializeField] private int maxLives = 3;
    [Header("Referencias UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private TMPro.TMP_Text doubleShotText;
    [SerializeField] private TMPro.TMP_Text highScoreText;
    [SerializeField] private TMPro.TMP_Text newRecordText;
    [SerializeField] private TMPro.TMP_Text highScoreHUD;
    [SerializeField] private TMPro.TMP_Text scoreGameOverText;
    private int score = 0;
    private int lives;
    private bool isGameOver = false;
    private bool isShielded = false;
    private bool isDoubleShot = false;
    private int highScore;
    void Awake()
    {
        // Patrón Singleton: asegurar una sola instancia
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        lives = maxLives;
        UpdateUI();
        gameOverPanel.SetActive(false);
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        newRecordText.gameObject.SetActive(false);
        
    }
    public void AddScore(int value)
    {
        if (isGameOver) return;
        score += value;
        UpdateUI();
    }
    public void PlayerHit()
    {
        Debug.Log("PLAYER HIT FUNCIONANDO");

        if (isShielded)
        {
            Debug.Log("ESCUDO BLOQUEO");
            isShielded = false;
            return;
        }

        lives--;
        Debug.Log("VIDAS: " + lives);

        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            StartCoroutine(DamageFlash());
        }
    }
    System.Collections.IEnumerator DamageFlash()
    {
        SpriteRenderer sr = FindAnyObjectByType<PlayerController>()
        .GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        // Flash rojo
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = originalColor;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = originalColor;
    }
    void UpdateUI()
    {
        scoreText.text = $"Puntaje: {score}";
        livesText.text = $"Vidas: {lives}";
        highScoreHUD.text = "Record: " + highScore;
    }
    void GameOver()
    {
        isGameOver = true;

        gameOverPanel.SetActive(true);

        // 🔥 MOSTRAR PUNTAJE
        scoreGameOverText.text = "Puntaje: " + score;

        // 🔥 GUARDAR RECORD
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            newRecordText.gameObject.SetActive(true);
        }

        // 🔥 MOSTRAR RECORD
        highScoreText.text = "Record: " + highScore;

        Time.timeScale = 0f;
    }
    // Llamado por el botón de reinicio
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ActivateDoubleShot()
    {
        StartCoroutine(DoubleShotCoroutine());
    }

    IEnumerator DoubleShotCoroutine()
    {
        isDoubleShot = true;

        doubleShotText.gameObject.SetActive(true);

        yield return new WaitForSeconds(5f);

        isDoubleShot = false;

        doubleShotText.gameObject.SetActive(false);
    }

    public void ActivateShield()
    {
        StartCoroutine(ShieldCoroutine());
    }

    IEnumerator ShieldCoroutine()
    {
        isShielded = true;

        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.ToggleShield(true);

        yield return new WaitForSeconds(4f);

        isShielded = false;

        if (player != null)
            player.ToggleShield(false);
    }
    public bool IsDoubleShot()
    {
        return isDoubleShot;
    }
}