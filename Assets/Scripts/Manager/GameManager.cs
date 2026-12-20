using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    private int _curentScore = 0;
    private int _currentLives = 3;

    private int _comboMajor = 0;
    private int _currentCombo = 0;
    private int _brickDeathCount = 0;
    private bool _ballLost = false;

    private bool _isShaking = false;

    #region Properties
    public static GameManager Instance
    {
        get { return _instance; }
    }

    public bool IsShaking { get => _isShaking; set => _isShaking = value; }
    public int CurentScore { get => _curentScore; set => _curentScore = value; }
    public int CurrentLives { get => _currentLives; set => _currentLives = value; }
    public bool BallLost { get => _ballLost; set => _ballLost = value; }
    public int CurrentCombo { get => _currentCombo; set => _currentCombo = value; }
    public int BrickDeathCount { get => _brickDeathCount; set => _brickDeathCount = value; }
    public int ComboMajor { get => _comboMajor; set => _comboMajor = value; }
    #endregion Properties


    #region Methods
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject); // supprime une instance précédente
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        BrickDeathCount = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            WonMenu();
            LevelManager.Instance.LevelCanLoadLevel = true;
            LevelManager.Instance.CurrentLevelIndexUnlock = 1; // Reset the current level index unlock to 1
            LevelManager.Instance.CurrentLevelIndexUnlock = 2; // Reset the current level index unlock to 1
            LevelManager.Instance.CurrentLevelIndexUnlock = 3; // Reset the current level index unlock to 1
        }
    }
    
    #region Menu

    public void EndMenu()
    {
        SceneManager.LoadScene("EndGameMenu");
    }
    public void WonMenu()
    {
        SceneManager.LoadScene("WonMenu");
    }


    #endregion Menu
 
    // public for other method of Menu Script 
    public void ResetGame()
    {
        CurentScore = 0;
        CurrentLives = 3;
        CurrentCombo = 1;
        BrickDeathCount = 0;
        ComboMajor = 1;
        BallLost = false;
    }

    public void AddScore(int score)
    {
        _curentScore += score * ComboMajor;
    }

    public void LoseLife()
    {
        CurrentLives--;
    }
    #endregion Methods
}
