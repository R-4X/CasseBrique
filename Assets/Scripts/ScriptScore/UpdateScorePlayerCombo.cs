using TMPro;
using UnityEngine;

public class UpdateScorePlayerCombo : MonoBehaviour
{
    #region Fields
    [Header("Metrics Text")]
    [SerializeField] private TMPro.TMP_Text _addedScoreText = null;
    [SerializeField] private TMPro.TMP_Text _currentComboText = null;
    #endregion Fields

    #region Methods
    void Update()
    {
        _addedScoreText.text = "+ " + (100 * GameManager.Instance.ComboMajor).ToString();
        _currentComboText.text = " Combo: x " + GameManager.Instance.ComboMajor.ToString();
    }
    #endregion Methods
}
