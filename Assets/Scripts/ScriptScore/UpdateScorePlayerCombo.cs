using System;
using UnityEngine;

public class UpdateScorePlayerCombo : MonoBehaviour
{
    [Header("Metrics Text")]
    [SerializeField] private TMPro.TMP_Text _scoreTextAdd = null;
    [SerializeField] private TMPro.TMP_Text _currentComboText = null;



    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _scoreTextAdd.text = "+ " + (100 *GameManager.Instance.ComboMajor).ToString();
        _currentComboText.text = " Combo: x " + GameManager.Instance.ComboMajor.ToString();
    }
}
