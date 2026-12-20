using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Attributs fields
    #region Fields
    private static GameManager _instance;
    private int _currentScore = 0;
    private int _currentLives = 3;
    private int _comboMajor = 0;
    private int _currentCombo = 0;
    private int _brickDeathCount = 0;
    private bool _ballLost = false;
    private bool _isShaking = false;
    #endregion

    #region Properties
    public static GameManager Instance
    {
        get { return _instance; }
    }
    public bool IsShaking { get => _isShaking; set => _isShaking = value; }
    public int CurrentScore { get => _currentScore; set => _currentScore = value; }
    public int CurrentLives { get => _currentLives; set => _currentLives = value; }
    public bool BallLost { get => _ballLost; set => _ballLost = value; }
    public int CurrentCombo { get => _currentCombo; set => _currentCombo = value; }
    public int BrickDeathCount { get => _brickDeathCount; set => _brickDeathCount = value; }
    public int ComboMajor { get => _comboMajor; set => _comboMajor = value; }
    #endregion Properties
    #endregion Attributs fields

    #region Methods
    #region Debug
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject); // Remove duplicate instance
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion Debug

    private void Start()
    {
        BrickDeathCount = 0;
    }

    #region Menu
    public void EndMenu()
    {
        string currentSceneName = "EndGameMenu";
        SceneManager.LoadScene(currentSceneName);
    }
    public void WonMenu()
    {
        string currentSceneName = "WonMenu";
        SceneManager.LoadScene(currentSceneName);
    }
    #endregion Menu

    #region Game Management
    // it's values use in attribute field
    public void ResetGame()
    {
        CurrentScore = 0;
        CurrentLives = 3;
        CurrentCombo = 1;
        BrickDeathCount = 0;
        ComboMajor = 1;
        BallLost = false;
    }

    public void AddScore(int score)
    {
        CurrentScore += score * ComboMajor;
    }

    public void LoseLife()
    {
        CurrentLives--;
    }
    #endregion Game Management
    #endregion Methods
}
