using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Brick : MonoBehaviour
{
    #region attributs fields
    [Header("Metrics")]
    [SerializeField] private Sprite[] _stateSprite;
    [SerializeField] private BoxCollider2D _collider;
    [SerializeField] private int _health = 1;
    [SerializeField] private int _score = 100;
    [SerializeField] private TMPro.TMP_Text _scoreText = null;

    [Header("Animation")]
    [SerializeField] private Animator _scoreAnimator;
    [SerializeField] private Animator _exploseAnimation;
    [SerializeField] private GameObject _particuleEffectDestroy;

    [Header("sprite")]
    [SerializeField] private SpriteRenderer _spriteRenderer = null;
    [SerializeField] private SpriteRenderer _spriteRendererDurability = null;
    [SerializeField] private Sprite[] _stateDurabilitySprite;
    private bool _breakable = true;

    [Header("Sound")]
    [SerializeField] private AudioClip _scoringSound;
    [SerializeField] private AudioClip _lightingSound;
    [SerializeField] private AudioSource _audioSourceReference;

    private float _duration = 0.6f;
    private bool _isOver = false;
    private bool _isFinished = false;
    #endregion attributs fields


    #region properties fields
    public int Health { get => _health; set => _health = value; }
    public Sprite[] StateSprite { get => _stateSprite; set => _stateSprite = value; }
    #endregion properties fields


    void Start()
    {
        Debug.Log(LevelManager.Instance.LevelCanLoadLevel);
        Time.timeScale = 1f;
    }

    private IEnumerator Shake()
    {
        Vector3 originalPosition = transform.position;
        float elapsed = 0.0f;
        while (elapsed < _duration)
        {
            float x = Random.Range(-0.1f, 0.1f);
            float y = Random.Range(-0.1f, 0.1f);
            transform.position = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;
            if (elapsed >= _duration)
            {
                originalPosition = transform.position;
            }
            yield return null;
        }
        transform.position = originalPosition;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ball")
        {
            GameManager.Instance.CurrentCombo++;
            GameManager.Instance.BrickDeathCount += 1;

            _particuleEffectDestroy.SetActive(true);
            Invoke(nameof(DisableParticuleEffect), 0.5f);
            Debug.Log(GameManager.Instance.BrickDeathCount);

            AddScore();
            _scoreAnimator.SetTrigger("PlayAnimation");

            if (_breakable)
            {   
                this.Health--;
                StartCoroutine(Shake());

                if (this.Health <= 0)
                {
                    _audioSourceReference.PlayOneShot(_lightingSound);
                    _collider.enabled = false;
                    _exploseAnimation.SetTrigger("PlayAnimation");
                    _spriteRendererDurability.color = new Color(0, 0, 0, 0);
                    _spriteRenderer.color = new Color(0, 0, 0, 0);
                    Destroy(this.gameObject, 0.5f);
                }
                else
                {
                    this._spriteRenderer.sprite = this._stateSprite[this.Health - 1];
                    _spriteRendererDurability.sprite = _stateDurabilitySprite[this.Health - 1];
                }
            }

            if (GameManager.Instance.BrickDeathCount >= LevelManager.Instance.NbrBrickToBreak)
            {
                Debug.Log(GameManager.Instance.BrickDeathCount);
                Debug.Log(LevelManager.Instance.NbrBrickToBreak);

                if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == false && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level4Unlock == false)
                {
                    LevelManager.Instance.Level2Unlock = true;
                    LoadLevelIndex();
                }
                else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level4Unlock == false)
                {
                    LevelManager.Instance.Level3Unlock = true;
                    LoadLevelIndex();
                }
                else if ((LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level4Unlock == false))
                {
                    LevelManager.Instance.Level4Unlock = true;
                    LoadLevelIndex();
                }
            }
        }
    } 

    private void DisableParticuleEffect()
    {
        _particuleEffectDestroy.SetActive(false);
    }
    #region Method Animation Lose/Victory
    // VICTORY ANIMATION
    private void LoadLevelIndex()
    {
        LevelManager.Instance.LevelCanLoadLevel = true;
        GameManager.Instance.WonMenu();
    }


    #endregion Method Animation Lose/Victory
    private void AddScore()
    {
        GameManager.Instance.AddScore(100);
        _audioSourceReference.PlayOneShot(_scoringSound);
    }        
   
    private void Update()
    {
        if (GameManager.Instance.CurrentLives <= 0)
        {
            _isOver = true; 
        }
    }
}
