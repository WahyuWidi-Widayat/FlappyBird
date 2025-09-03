using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    public float jumpForce;
    public GameObject loseScreenUI;
    bool isGameOver = false;
    public Text scoreUI, hiScoreUI;
    public int score, hiScore;
    string HISCORE = "HISCORE";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

void Start()
    {
        hiScore = PlayerPrefs.GetInt(HISCORE);
      
    }
    void Update()
    {
        PlayerJump();
    }

    void PlayerJump()
    {
        if (!isGameOver && Input.GetMouseButtonDown(0))
        {
            AudioManager.singleton.playSound(0);
            rb.linearVelocity = Vector2.up * jumpForce;
        }
    }

    void PlayerLose()
    {
        AudioManager.singleton.playSound(1);
        if (score > hiScore)
        {
            hiScore = score;
            PlayerPrefs.SetInt(HISCORE, hiScore);
        }
        
        hiScoreUI.text = "HISCORE : " + hiScore.ToString();
       
        isGameOver = true;
        loseScreenUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("rintang"))
        {
            PlayerLose();
        }
    }

    void addScore()
    {
        AudioManager.singleton.playSound(2);
        score++;
        scoreUI.text = "score : " + score.ToString();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("score"))
        {
           addScore();
        }
    }
}
