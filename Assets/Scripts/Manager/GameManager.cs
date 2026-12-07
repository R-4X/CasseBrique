using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    private int _curentScore = 0;
    private int _currentLives = 3;

    private int _comboMajor = 0;
    private string _currentLevel = "TutoLevel";
    private int _currentCombo = 0;
    private int _brickDeathCount = 0;
    private bool _ballLost = false;

    #region Properties
    public static GameManager Instance
    {
        get { return _instance; }
    }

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
        DontDestroyOnLoad(gameObject); // conserve l'objet entre scènes
    }

    private void Start()
    {
        BrickDeathCount = 0;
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

        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        CurentScore = 0;
        CurrentLives = 3;
        CurrentCombo = 0;
        BrickDeathCount = 0;
        ComboMajor = 0;
        BallLost = false;
    }

    public void AddScore(int score)
    {
        _curentScore += score * ComboMajor;
    }

    public void LoseLife()
    {
        _currentLives--;
    }
    #endregion Methods
}
