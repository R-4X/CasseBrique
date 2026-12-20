using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UpdateUISelectionLevel : MonoBehaviour
{
    #region Fields
    [Header("Level Data")]
    [SerializeField] private string[] _nameTextLevel;
    [SerializeField] private Sprite[] _spritesLevel;
    [SerializeField] private Button[] _imageSpriteLevel;
    [SerializeField] private TMPro.TMP_Text[] _textLevel;

    [Header ("Animation")]
    [SerializeField] private GameObject _animationWinter;
    [SerializeField] private GameObject _animationAutumn;
    [SerializeField] private GameObject _animationSummer;
    #endregion Fields


    #region Methods
    #region Lifecycle
    private void Start()
    {
        UpdateUI();

    }
    #endregion Lifecycle

    #region UI Update
    private void UpdateUI()
    {
        Debug.Log("Level1Unlock: " + LevelManager.Instance.Level1Unlock);
        if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == false && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level4Unlock == false)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            LevelManager.Instance.LevelCanLoadLevel = true;
            _animationWinter.SetActive(false);
            _animationAutumn.SetActive(false);
            _animationSummer.SetActive(false);
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level4Unlock == false)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            LevelManager.Instance.LevelCanLoadLevel = true;
            _animationWinter.SetActive(false);
            _animationAutumn.SetActive(false);
            _animationSummer.SetActive(true);
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == false)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            _textLevel[2].text = _nameTextLevel[2].ToString();
            _imageSpriteLevel[2].image.sprite = _spritesLevel[2];
            LevelManager.Instance.LevelCanLoadLevel = true;
            _animationWinter.SetActive(false);
            _animationAutumn.SetActive(true);
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == true)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            _textLevel[2].text = _nameTextLevel[2].ToString();
            _imageSpriteLevel[2].image.sprite = _spritesLevel[2];
            _textLevel[3].text = _nameTextLevel[3].ToString();
            _imageSpriteLevel[3].image.sprite = _spritesLevel[3];

            LevelManager.Instance.LevelCanLoadLevel = true;
            _animationWinter.SetActive(true);
        }
    }
    #endregion UI Update

    #region Level Loading
    public void ResetLevelLoadPermission()
    {
        LevelManager.Instance.LevelCanLoadLevel = false;
    }

    // Allow to references name of level in the button 
    public void UpdateLevelUI(string levelName)
    {
        if (LevelManager.Instance.LevelCanLoadLevel)
        {
            Debug.Log("Loading level: " + levelName);
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene(levelName);
        }
        
    }
    #endregion Level Loading
    #region load Level by button
    public void LoadLevelSummer()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level2Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel == true && LevelManager.Instance.Level2Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("SummerLevel"); 
        }
    }

    public void LoadLevelSpring()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level1Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel == true && LevelManager.Instance.Level1Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("LevelTuto");
        }
    }

    public void LoadLevelFall()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level3Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel == true && LevelManager.Instance.Level3Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("AutumnLevel");
        }
    }

    public void LoadLevelWinter()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level4Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel == true && LevelManager.Instance.Level4Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("WinterLevel");
        }
    }
    #endregion load Level by button
    #endregion Methods
}
