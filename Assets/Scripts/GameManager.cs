using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int world { get; private set; } = 1;
    public int stage { get; private set; } = 1;
    public int lives { get; private set; } = 3;
    public int coins { get; private set; } = 0;

    [Header("UI (Arayüz) Elemanları")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI timeText;  
    public GameObject gameOverUI;
    public GameObject victoryUI;

    [Header("Süre Ayarları")]
    public float maxTime = 400f; 
    private float timeLeft;

    [Header("Ses (Audio) Elemanları")]
    public AudioSource audioSource; 
    public AudioClip coinSound;     
    public AudioClip deathSound;    
    public AudioClip victorySound;  
    public AudioClip extraLifeSound;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        Application.targetFrameRate = 60;
        NewGame();
    }

    private void Update()
    {
        if (Time.timeScale > 0f && timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            
            if (timeText != null) {
                // YENİ EKLENEN KISIM: Artık TIME yazısı ezilmeyecek
                timeText.text = "TIME\n" + Mathf.CeilToInt(timeLeft).ToString("D3"); 
            }

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                ResetLevel(3f);
            }
        }
    }

    public void NewGame()
    {
        StopAllCoroutines(); 

        lives = 3;
        coins = 0;
        timeLeft = maxTime;
        Time.timeScale = 1f; 

        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (victoryUI != null) victoryUI.SetActive(false);

        UpdateUI(); 
        LoadLevel(1, 1);
    }

    public void GameOver()
    {
        if (gameOverUI != null) {
            gameOverUI.SetActive(true);
            Time.timeScale = 0f; 
        } else {
            NewGame(); 
        }
    }

    public void LevelComplete()
    {
        StartCoroutine(LevelCompleteSequence());
    }

    private IEnumerator LevelCompleteSequence()
    {
        if (victoryUI != null) {
            victoryUI.SetActive(true);
        }

        if (audioSource != null && victorySound != null) {
            audioSource.PlayOneShot(victorySound);
            yield return new WaitForSecondsRealtime(victorySound.length);
        }
        else {
            yield return new WaitForSecondsRealtime(1f);
        }

        Time.timeScale = 0f; 
    }

    public void LoadLevel(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        timeLeft = maxTime;
        SceneManager.LoadScene($"{world}-{stage}");
    }

    public void ResetLevel(float delay)
    {
        if (audioSource != null && deathSound != null) {
            audioSource.PlayOneShot(deathSound);
        }

        CancelInvoke(nameof(ResetLevel));
        Invoke(nameof(ResetLevel), delay);
    }

    public void ResetLevel()
    {
        lives--;

        if (lives > 0) {
            LoadLevel(world, stage);
            UpdateUI();
        } else {
            GameOver();
        }
    }

    public void AddCoin()
    {
        coins++;

        if (audioSource != null && coinSound != null) {
            audioSource.PlayOneShot(coinSound);
        }

        if (coins == 100)
        {
            coins = 0;
            AddLife();
        }

        UpdateUI(); 
    }

    public void AddLife()
    {
        lives++;
        UpdateUI();

        if (audioSource != null && extraLifeSound != null) {
            audioSource.PlayOneShot(extraLifeSound);
        }
    }

    private void UpdateUI()
    {
        if (coinText != null) {
            coinText.text = "X" + coins.ToString("D2");
        }
        
        if (livesText != null) {
            livesText.text = lives.ToString("D2");
        }
    }
}