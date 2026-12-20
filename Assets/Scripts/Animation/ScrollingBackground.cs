using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    #region attributs fields
    [Header("Metrics")]
    [SerializeField] private float _scrollSpeed = 0.1f;
    [SerializeField] private Renderer _backgroundRenderer;

    [Header("Sound")]
    [SerializeField] private AudioClip _noiseSound;
    [SerializeField] private AudioSource _audioSourceReference;
    #endregion attributs fields

    void Update()
    {
        _backgroundRenderer.material.mainTextureOffset += new Vector2(_scrollSpeed * Time.deltaTime, 0);
    }
}
