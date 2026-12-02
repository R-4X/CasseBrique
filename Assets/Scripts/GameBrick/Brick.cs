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
    [SerializeField] private AudioClip _starSound;
    [SerializeField] private AudioClip _windSound;
    [SerializeField] private AudioSource _audioSourceReference;

    private float _delay = 0.5f;
    private bool _isOver= false;
    #endregion attributs fields


    #region properties fields
    public int Health { get => _health; set => _health = value; }
    public Sprite[] StateSprite { get => _stateSprite; set => _stateSprite = value; }
    #endregion properties fields


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        if (!_breakable)
        {Debug.LogWarning("Brick is not breakable, please set the breakable property to true.");
            
        }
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

                if (this.Health <= 0)
                {
                    _collider.enabled =false;
                    _exploseAnimation.SetTrigger("PlayAnimation");
                    _spriteRenderer.color = new Color(0,0,0,0);
                    Destroy(this.gameObject, 0.7f);
                }
                else
                {
                    this._spriteRenderer.sprite = this._stateSprite[this.Health-1];
                    _spriteRendererDurability.sprite = _stateDurabilitySprite[this.Health-1];
                }
            }

            if (GameManager.Instance.BrickDeathCount >= LevelManager.Instance.NbrBrickToBreak)
            {
                Debug.Log(GameManager.Instance.BrickDeathCount);
                Debug.Log(LevelManager.Instance.NbrBrickToBreak);

                if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == false && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level3Unlock == false)
                {
                    Debug.Log("Level 2 debloc ");

                    LevelManager.Instance.Level2Unlock = true;
                    LoadLevelIndex();
                }
                else if (LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == false && LevelManager.Instance.Level3Unlock == false)
                {
                    Debug.Log("Level 3 debloc ");
                    LevelManager.Instance.Level3Unlock = true;
                    LoadLevelIndex();
                }
                else if ((LevelManager.Instance.Level1Unlock == true && LevelManager.Instance.Level2Unlock == true && LevelManager.Instance.Level3Unlock == true && LevelManager.Instance.Level3Unlock == false))
                {
                    Debug.Log("Level 4 debloc ");
                    LevelManager.Instance.Level4Unlock = true;
                    LoadLevelIndex();
                }
            }
        }
    }

    private void DisableParticuleEffect()
    {
        _particuleEffectDestroy.SetActive(false);
        _audioSourceReference.PlayOneShot(_starSound,1.5f);
        _audioSourceReference.PlayOneShot(_windSound,3f);
    }
    #region Method Animation Lose/Victory
    // VICTORY ANIMATION
    private void LoadLevelIndex()
    {
        LevelManager.Instance.LevelCanLoadLevel = true;
        GameManager.Instance.WonMenu();
    }


    private void OnStopAnimationBadEnd()
    {
        Debug.Log("Lose");
        LevelManager.Instance.LevelCanLoadLevel = true;
        GameManager.Instance.EndMenu();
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
