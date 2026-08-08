using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Gameplay,
        Paused,
        GameOver
    }

    public GameState currentState;
    public GameState prevState;

    [Header("UI")]
    public GameObject pauseScreen;
    public GameObject resultScreen;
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
            case GameState.Gameplay:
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
                    Debug.Log("Game is over");
                }
                DisplayResult();
                break;
            default:
                Debug.Log("Incorrect Game State");
                break;
        }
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
    }

    public void GameOver()
    {
        ChangeState(GameState.GameOver);
    }

    void DisplayResult()
    {
        resultScreen.SetActive(true);
    }

    public void AssignChosenCharacterUI(CharacterScriptableObject characterData)
    {
        characterIcon.sprite = characterData.Icon;
        characterName.text = characterData.Name;
    }

    public void AssignLevelReached(int level)
    {
        levelReached.text = "Level: " + level;
    }

    public void AssignTotalTime(float time)
    {
       // totalTime.text = "Time: " + time;
    }
}
