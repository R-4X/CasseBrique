using UnityEngine;
using UnityEngine.UI;

public class UpdateScore : MonoBehaviour
{
    #region Fields
    [Header("Text UI to update")]
    [SerializeField] private TMPro.TMP_Text _scoreText;
    [SerializeField] private TMPro.TMP_Text _lifeText;
    #endregion Fields

    #region Methods
    private void Update()
    {
        _scoreText.text = "Score: " + GameManager.Instance.CurrentScore.ToString();
        _lifeText.text = "Lives: " + GameManager.Instance.CurrentLives.ToString();
    }
    #endregion
}
