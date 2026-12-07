using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UpdateUISelectionLevel : MonoBehaviour
{

    // UI MAJ needs
    [SerializeField] private string[] _nameTextLevel;  // player name of level
    [SerializeField] private Sprite[] _spritesLevel;
    // Reference to the UI Text and SpriteRenderer for updating the level name and sprite
    [SerializeField] private Button[] _imageSpriteLevel;
    [SerializeField] private TMPro.TMP_Text[] _textLevel;




    // allow to MAJ the UI of the level name and sprite based on NEW LEVEL UNLOCK 
    private void UpdateUI()
    {
        Debug.Log("Level1Unlock: " + LevelManager.Instance.Level1Unlock);
        if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == false && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level4Unlock == false && LevelManager.Instance.Level5Unlock == false && LevelManager.Instance.Level6Unlock == false)   //LevelManager.Instance.LevelUnlock[1]
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            LevelManager.Instance.LevelCanLoadLevel = true;
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level4Unlock == false && LevelManager.Instance.Level5Unlock == false && LevelManager.Instance.Level6Unlock == false)  //LevelManager.Instance.LevelUnlock[2]
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            LevelManager.Instance.LevelCanLoadLevel = true;
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == false && LevelManager.Instance.Level5Unlock == false && LevelManager.Instance.Level6Unlock == false)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            _textLevel[2].text = _nameTextLevel[2].ToString();
            _imageSpriteLevel[2].image.sprite = _spritesLevel[2];
            LevelManager.Instance.LevelCanLoadLevel = true;
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == true && LevelManager.Instance.Level5Unlock == false && LevelManager.Instance.Level6Unlock == false)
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
        }

        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == true && LevelManager.Instance.Level5Unlock == false && LevelManager.Instance.Level6Unlock == false)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            _textLevel[2].text = _nameTextLevel[2].ToString();
            _imageSpriteLevel[2].image.sprite = _spritesLevel[2];
            _textLevel[3].text = _nameTextLevel[3].ToString();
            _imageSpriteLevel[3].image.sprite = _spritesLevel[3];
            _textLevel[4].text = _nameTextLevel[4].ToString();
            _imageSpriteLevel[4].image.sprite = _spritesLevel[4];

            LevelManager.Instance.LevelCanLoadLevel = true;
        }
        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == true && LevelManager.Instance.Level5Unlock == true && LevelManager.Instance.Level6Unlock == false)
        {
            _textLevel[0].text = _nameTextLevel[0].ToString();
            _imageSpriteLevel[0].image.sprite = _spritesLevel[0];
            _textLevel[1].text = _nameTextLevel[1].ToString();
            _imageSpriteLevel[1].image.sprite = _spritesLevel[1];
            _textLevel[2].text = _nameTextLevel[2].ToString();
            _imageSpriteLevel[2].image.sprite = _spritesLevel[2];
            _textLevel[3].text = _nameTextLevel[3].ToString();
            _imageSpriteLevel[3].image.sprite = _spritesLevel[3];
            _textLevel[4].text = _nameTextLevel[4].ToString();
            _imageSpriteLevel[4].image.sprite = _spritesLevel[4];
            _textLevel[5].text = _nameTextLevel[5].ToString();
            _imageSpriteLevel[5].image.sprite = _spritesLevel[5];
            LevelManager.Instance.LevelCanLoadLevel = true;
        }
        else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == true && LevelManager.Instance.Level5Unlock == true && LevelManager.Instance.Level6Unlock == false)
        {
            Debug.Log("All levels unlocked");
        }
        }



    public void VerificationLevelButton()
    {
        LevelManager.Instance.LevelCanLoadLevel = false;
    }

    // Allow to references name of level in the button 
    public void UpdateLevelUI(string name)
    {

        if (LevelManager.Instance.LevelCanLoadLevel)
        {
            Debug.Log("Loading level: " + name);
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene(name);
        }
        else
        {
            Debug.Log("Level is locked. Cannot load level: " + name);
        }
        
    }

    public void LoadLevelSummer()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level2Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel = true && LevelManager.Instance.Level2Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("SummerLevel"); 
        }
        else
            Debug.Log("No");
    }

    public void LoadLevelSpring()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level1Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel = true && LevelManager.Instance.Level1Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("LevelTuto");
        }
        else
            Debug.Log("No");
    }

    public void LoadLevelFall()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level3Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel = true && LevelManager.Instance.Level3Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("AutomneLevel");
        }
        else
            Debug.Log("No");
    }

    public void LoadLevelWinter()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Debug.Log(LevelManager.Instance.Level4Unlock);
        if (LevelManager.Instance.LevelCanLoadLevel = true && LevelManager.Instance.Level4Unlock == true)
        {
            GameManager.Instance.ResetGame();
            LevelManager.Instance.LevelCanLoadLevel = false;
            SceneManager.LoadScene("WinterLevel");
        }
        else
            Debug.Log("No");
    }

    private void Start()
    {
        UpdateUI();
    }
    private void Update()
    {
    }
}
