using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

public class DeathZoneBall: MonoBehaviour
{
    #region serialized fields
    //[SerializeField] private TMPro.TMP_Text _ballCountText;
    [SerializeField] private Rigidbody2D _rbBall;
    [SerializeField] private GameObject _prefabBall;
    [SerializeField] private Transform _ballInitialPosition = null;

    [Header("Animation")]
    [SerializeField] private Animator _lifeAnimator;
    [SerializeField] private Animator _backgroundAnimator;
    [SerializeField] private Animator _shakeCamera;
    [SerializeField] private GameObject _particuleEffect;
    private MovementPaddle _movementPaddle;

    [Header("Sound")]
    [SerializeField] private AudioClip _loseBallSound;
    [SerializeField] private AudioClip _shakingSound;
    [SerializeField] private AudioSource _audioSourceReference;
    #endregion serialized fields


    #region private attribut fields
    private float _delayToSpawnNewBall = 2f;
    private float _timer = 0f;
    #endregion private attribut fields
    private bool _newBallSpawned = false;


    #region Methods
    private void DelayToSpawnNewBall()
    {
        if (_timer >= _delayToSpawnNewBall)
        {
            _timer = 0f;
            _newBallSpawned = false;
            GameManager.Instance.BallLost = false;
        }
        else
        {
            _timer += Time.deltaTime;
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _newBallSpawned = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name =="Ball")
        {
            GameManager.Instance.CurrentLives--;
            _audioSourceReference.PlayOneShot(_loseBallSound);
            _lifeAnimator.SetTrigger("PlayAnimation");
            _shakeCamera.SetTrigger("IsShaking");
            _audioSourceReference.PlayOneShot(_shakingSound,1f);
            Time.timeScale = 0.5f;
            _particuleEffect.SetActive(true);

            //shaking camera
            GameManager.Instance.IsShaking = false;

            Invoke(nameof(DisableParticuleEffect), 3.5f);

            if (GameManager.Instance.CurrentLives <= 0)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("EndGameMenu");
            }

            else
            { 
                GameManager.Instance.BallLost = true;
                collision.gameObject.transform.position = _ballInitialPosition.position;
                collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            }
        }
    }

    private void DisableParticuleEffect()
    {
        _particuleEffect.SetActive(false);
    }

        // Update is called once per frame
        void Update()
        {
            if (_newBallSpawned == true)
            {
                DelayToSpawnNewBall();
            }
        
        }
    #endregion Methods
 }
