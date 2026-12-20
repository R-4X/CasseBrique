using UnityEngine;


public class LevelManager : MonoBehaviour
{
    #region Attributes
    private static LevelManager _instance;
    private int _currentLevelIndexUnlock = 1;
    private int _nbrBrickToBreak = 32;

    // Bool for eatch level Unlock 
   private bool _level1Unlock = true;
    private bool _level2Unlock = false;
    private bool _level3Unlock = false;
    private bool _level4Unlock = false;
    private bool _levelCanLoadLevel = false;
    #endregion Attributes


    #region Properties
    public static LevelManager Instance { get => _instance; set => _instance = value; }
    public int NbrBrickToBreak { get => _nbrBrickToBreak; set => _nbrBrickToBreak = value; }
    public int CurrentLevelIndexUnlock { get => _currentLevelIndexUnlock; set => _currentLevelIndexUnlock = value; }


    #region Bool for each level unlock
    public bool Level1Unlock { get => _level1Unlock; set => _level1Unlock = value; }
    public bool Level2Unlock { get => _level2Unlock; set => _level2Unlock = value; }
    public bool Level3Unlock { get => _level3Unlock; set => _level3Unlock = value; }
    public bool Level4Unlock { get => _level4Unlock; set => _level4Unlock = value; }
    public bool LevelCanLoadLevel { get => _levelCanLoadLevel; set => _levelCanLoadLevel = value; }
    #endregion Bool for each level unlock
    #endregion Properties


    #region Methods
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LevelCanLoadLevel = true;
    }
    #endregion Methods
}
