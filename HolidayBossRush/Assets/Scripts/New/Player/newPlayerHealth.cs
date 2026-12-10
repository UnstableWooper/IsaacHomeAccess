using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class newPlayerHealth : MonoBehaviour
{
    [System.Serializable]
    public struct LetterScore
    {
        public float scorePrecent;
        public char letter;
    }
    [SerializeField] private LetterScore[] letterScore;

    [SerializeField] private Image healthBar;
    [SerializeField] private GameObject loseSprite;
    [SerializeField] private TMP_Text loseText;
    [SerializeField] private GameObject winSprite;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Vector2 knockbackForce;
    [SerializeField] private float iFrames;
    [SerializeField] private float health;

    [SerializeField] bool imortal;

    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;

    private float _iFramesTimer;
    private Vector2 _velocity;

    private GameObject _boss;
    private BossHP _bossHp;
    public float maxTime;
    private float timer;

    private bool _pauseMenu;

    public Damage GameObjectDamage { get; set; }

    public float totalAccuracy;

    public List<LetterScore> GradeTier;
    private void Update()
    {

        timer += Time.deltaTime;

        _iFramesTimer -= Time.deltaTime;

        healthBar.fillAmount = health / 5;
        healthBar.color = new Color(1 - (health / 5), 0 + (health / 5), 0);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!_pauseMenu)
            {
                _pauseMenu = true;
                Time.timeScale = 0;
                Pause();
            }
            else
            {
                _pauseMenu = false;
                Time.timeScale = 1;
                Pause();
            }
        }

        if (GameObjectDamage != null)
        {
            if (GameObjectDamage.collidingPlayer)
            {
                TakeDamage(GameObjectDamage.damage, GameObjectDamage.gameObject);
                if (GameObjectDamage.onCollionDestroy)
                    Destroy(GameObjectDamage.gameObject);
            }
        }

    }
    private void Start()
    {
        PlayerGun playerGun = FindObjectOfType<PlayerGun>().GetComponent<PlayerGun>();
        _boss = GameObject.FindGameObjectWithTag("Boss");
        _bossHp = _boss.GetComponent<BossHP>();
        winSprite.SetActive(false);
        loseSprite.SetActive(false);
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

    }

    public void TakeDamage(int DamageDelt, GameObject gameobject)
    {

        if (_iFramesTimer < 0)//&& gameObjectDamage.canDamage)
        {
            health -= DamageDelt;

            _iFramesTimer = iFrames;

            _velocity = _rigidbody.velocity;
            if (gameobject.transform.position.x < transform.position.x)
            {
                _velocity = new Vector2(knockbackForce.x, knockbackForce.y);
            }
            else if (gameobject.transform.position.x > transform.position.x)
            {
                _velocity = new Vector2(-knockbackForce.x, knockbackForce.y);
            }
            else
            {
                _velocity = new Vector2(0, knockbackForce.y);
            }
            _rigidbody.AddForce(_velocity, ForceMode2D.Impulse);
            StartCoroutine("FreezeVelocity");


            if (health > 0)
            {
                StartCoroutine(DamageDisplay());
            }
            else if (!imortal)
            {
                lose();
            }
        }
    }

    IEnumerator FreezeVelocity()
    {
        newPlayerMovement playerMovement = gameObject.GetComponent<newPlayerMovement>();
        playerMovement.FreezeVelocity = true;
        yield return new WaitForSeconds(0.2f);
        playerMovement.FreezeVelocity = false;
    }

    private IEnumerator DamageDisplay()
    {
        while (_iFramesTimer >= 0)
        {
            _spriteRenderer.color = Color.gray;
            yield return new WaitForSeconds(0.175f);
            _spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.175f);
        }
    }

    private void lose()
    {
        PlayerGun playerGun = FindObjectOfType<PlayerGun>().GetComponent<PlayerGun>();
        float bossHits = playerGun.TotalHits;
        float playerShots = playerGun.Shots;
        if (playerShots != 0)
            totalAccuracy = Mathf.RoundToInt((bossHits / playerShots) * 100);
        loseSprite.SetActive(true);

        float trueHP = _bossHp.trueBossHp;
        float maxHP = _bossHp.maxHP;
        float progress = (trueHP / maxHP) * 100;
        Destroy(gameObject);
    }

    public IEnumerator win()
    {

        PlayerGun playerGun = FindObjectOfType<PlayerGun>().GetComponent<PlayerGun>();
        float bossHits = playerGun.TotalHits;
        float playerShots = playerGun.Shots;
        if (playerShots != 0)
            totalAccuracy = Mathf.RoundToInt((bossHits / playerShots) * 100);
        int ScorePercentage = Mathf.RoundToInt((totalAccuracy + (timer < maxTime ? 100 : timer < maxTime*2 ? 75 : 50) + health * 20) / 3);

        char finalGrade = GetLetterScoreFromPercent(ScorePercentage);

        TimeSpan timeSpan = TimeSpan.FromSeconds(Mathf.RoundToInt(timer));

        if(ScorePercentage >= PlayerPrefs.GetInt("Scene" + SceneManager.GetActiveScene().buildIndex.ToString() + "ScorePercentageTracker")
            || SceneManager.GetActiveScene().buildIndex.ToString() == "")
        {

            PlayerPrefs.SetInt("Scene" + SceneManager.GetActiveScene().buildIndex.ToString()
                + "ScorePercentageTracker", ScorePercentage);
            PlayerPrefs.SetString("Scene" + SceneManager.GetActiveScene().buildIndex.ToString()
                + "GradeTracker", finalGrade.ToString());
            PlayerPrefs.SetString("Scene" + SceneManager.GetActiveScene().buildIndex.ToString()
                + "TimeTracker", timeSpan.ToString(@"mm\:ss"));
            PlayerPrefs.SetString("Scene" + SceneManager.GetActiveScene().buildIndex.ToString()
                + "HealthTracker", health.ToString());
            PlayerPrefs.SetString("Scene" + SceneManager.GetActiveScene().buildIndex.ToString()
                + "AccuracyTracker", totalAccuracy.ToString());
            PlayerPrefs.Save();
        }

            winText.text =
                $"Time...........{timeSpan.ToString(@"mm\:ss")}s\n" +
                $"HP Bonus.......{health}/{5}\n" +
                $"Accuracy.......{totalAccuracy}\n" +
                $"GRADE...{finalGrade}";

        yield return new WaitForSeconds(2f);

        winSprite.SetActive(true);
        Destroy(gameObject);

        Time.timeScale = 0;
    }

    public char GetLetterScoreFromPercent(int currentPercent)
    {
        foreach (LetterScore letter in GradeTier)
        {
            if (currentPercent >= letter.scorePrecent)
            {
                return letter.letter;
            }
        }
        return 'C';
    }

    public void Pause()
    {
        pauseMenu.SetActive(_pauseMenu);
    }
}