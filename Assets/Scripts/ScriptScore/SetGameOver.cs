using UnityEngine;

public class SetGameOver : MonoBehaviour
{
    #region Fields
    [Header("UI to Update")]
    [SerializeField] private TMPro.TMP_Text _currentScorePlayer;
    #endregion Fields

    #region Methods 
    private void Start()
    {
        SetScore();
    }

    private void SetScore()
    {
        _currentScorePlayer.text = GameManager.Instance.CurrentScore.ToString();
    }
    #endregion Methods 
}
