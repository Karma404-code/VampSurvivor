using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Loading,
        Gameplay,
        Paused,
        GameOver,
        LevelUp
    }

    public GameState currentState;
    public GameState prevState;

    [Header("UI")]
    public GameObject pauseScreen;
    public GameObject resultScreen;
    public GameObject levelUpScreen;
    public GameObject loadingScreen;

    public TextMeshProUGUI healthDisplay;
    public TextMeshProUGUI recoveryDisplay;
    public TextMeshProUGUI mightDisplay;
    public TextMeshProUGUI speedDisplay;
    public TextMeshProUGUI projectileSpeedDisplay;

    [Header("Game Over")]
    public bool isGameOver = false;

    [Header("Result Screen")]
    public Image characterIcon;
    public TextMeshProUGUI characterName;
    public TextMeshProUGUI levelReached;
    public TextMeshProUGUI totalTime;

    [Header("Stop Watch")]
    public float timeLimit;
    float stopWatch;
    public TextMeshProUGUI stopWatchDisplay;

    public bool choosingUpgrade = false;
    public bool generatingMap = true;

    int level = 1;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DisableScreen();
    }

    void Update()
    {
        switch(currentState)
        {
            case GameState.Loading:
                if (generatingMap)
                {
                    loadingScreen.SetActive(true);
                    Time.timeScale = 0f;
                }
                break;
            case GameState.Gameplay:
                UpdateStopWatch();
                PauseSystem();
                break;
            case GameState.Paused:
                PauseSystem();
                break;
            case GameState.GameOver:
                if (!isGameOver)
                {
                    isGameOver = true;
                    Time.timeScale = 0f;
                    AssignResultDetail();
                    Debug.Log("Game is over");
                }
                DisplayResult();
                break;
            case GameState.LevelUp:
                if (!choosingUpgrade)
                {
                    choosingUpgrade = true;
                    Time.timeScale = 0f;
                    levelUpScreen.SetActive(true);
                }
                break;
            default:
                Debug.Log("Incorrect Game State");
                break;
        }
    }

    public void MapGenerated()
    {
        generatingMap = false;
        Time.timeScale = 1f;
        loadingScreen.SetActive(false);
        ChangeState(GameState.Gameplay);

    }

    void ChangeState(GameState newState)
    {
        prevState = currentState;
        currentState = newState;
    }

    public void PauseGame()
    {
        if (currentState != GameState.Paused)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;
            pauseScreen.SetActive(true);
            Debug.Log("game is paused");
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            ChangeState(prevState);
            pauseScreen.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    void PauseSystem()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.Paused)
            {
                ResumeGame();
            } else
            {
                PauseGame();
            }
        }
    }

    public void DisableScreen()
    {
        pauseScreen.SetActive(false);
        resultScreen.SetActive(false);
        levelUpScreen.SetActive(false);
        loadingScreen.SetActive(false);
    }

    public void GameOver()
    {
        ChangeState(GameState.GameOver);
    }

    void DisplayResult()
    {
        resultScreen.SetActive(true);
        stopWatchDisplay.enabled = false;
    }

    public void AssignChosenCharacterUI(CharacterScriptableObject characterData)
    {
        characterIcon.sprite = characterData.Icon;
        characterName.text = characterData.Name;
    }

    public void AssignResultDetail()
    {
        levelReached.text = "Level: " + level;
        totalTime.text = "Time: " + (int) stopWatch;
    }

    public void UpdateStopWatch()
    {
        stopWatch += Time.deltaTime;
        UpdateStopWatchDisplay();
        if (stopWatch >= timeLimit)
        {
            GameOver();
        }
    }

    void UpdateStopWatchDisplay()
    {
        int minute = Mathf.FloorToInt(stopWatch / 60);
        int sec = Mathf.FloorToInt(stopWatch % 60);

        stopWatchDisplay.text = string.Format("{0:00}:{1:00}",minute, sec);
    }

    public void LevelUp()
    {
        ChangeState(GameState.LevelUp);
        level++;
    }

    public void LevelUpEnd()
    {
        choosingUpgrade = false;
        levelUpScreen.SetActive(false);
        ChangeState(GameState.Gameplay);
        Time.timeScale = 1f;
    }

}
