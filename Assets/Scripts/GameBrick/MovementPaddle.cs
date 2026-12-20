using UnityEngine;

public class MovementPaddle : MonoBehaviour
{
    #region Attributes
    [Header("Metrics")]
    [SerializeField] private float _speedPaddle = 5f;
    [SerializeField] private Rigidbody2D _rigidbodyPaddle = null;
    private Vector2 _lastVectorPaddleMovement;
    private float _maxBounceAngle = 75f;

    [Header("Sound")]
    [SerializeField] private AudioClip _ballSound;
    [SerializeField] private AudioSource _audioSourceReference;

    [Header("Animation")]
    [SerializeField] private Animator _indicationPlayerInput;
    [SerializeField] private Animator _bouncyBallEffect;
    [SerializeField] private Animator _rightMovementEffect;
    [SerializeField] private Animator _leftMovementEffect;
    [SerializeField] private Animator _ballPaddleEffect;
    #endregion Attributes


    #region Properties
    public Vector2 LastVectorPaddleMovement { get => _lastVectorPaddleMovement; set => _lastVectorPaddleMovement = value; }
    #endregion Properties


    #region Methods
    #region Debug
    // Vérification of composants 
    private void Awake()
    {
        if (_rigidbodyPaddle == null)
        {
            _rigidbodyPaddle = GetComponent<Rigidbody2D>();
        }

        if (_audioSourceReference == null)
        {
            _audioSourceReference = GetComponent<AudioSource>();
        }
    }
    #endregion Debug

    #region Movement
    private void Movement()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.Q))
        {

            _leftMovementEffect.gameObject.SetActive(true);
            _leftMovementEffect.SetTrigger("PlayAnimation");
            this.transform.position += Vector3.left * Time.deltaTime * _speedPaddle;
            _indicationPlayerInput.SetTrigger("StopAnimation");
        }
        else if(Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            _rightMovementEffect.gameObject.SetActive(true);
            _rightMovementEffect.SetTrigger("PlayAnimation");
            this.transform.position += Time.deltaTime * _speedPaddle *Vector3.right;
            _indicationPlayerInput.SetTrigger("StopAnimation");
        }
        else
        {
            _rightMovementEffect.gameObject.SetActive(false);
            _leftMovementEffect.gameObject.SetActive(false);
        }
    }

    private void ResetPaddle()
    {
        this.transform.position = new Vector2(0f, this.transform.position.y); //   0, -3.5f, 0);
        this._rigidbodyPaddle.linearVelocity = Vector2.zero;
    }

    private void StopBouncyEffect()
    {
        _bouncyBallEffect.gameObject.SetActive(false);
    }
    #endregion Movement

    #region Collision
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // tuto : https://www.youtube.com/watch?v=RYG8UExRkhA&t=2649s
        GameManager.Instance.CurrentCombo = 0;

        if (collision.gameObject.CompareTag("Ball"))
        {
            Debug.Log("Collision with ball");
            _bouncyBallEffect.gameObject.SetActive(true);
            _bouncyBallEffect.SetTrigger("PlayAnimation");
            Invoke("StopBouncyEffect", 1f);
            _ballPaddleEffect.SetTrigger("PlayAnimationBall");
        }
        

        _audioSourceReference.PlayOneShot(_ballSound);
        Ball ball = collision.gameObject.GetComponent<Ball>();
        if (ball != null)
        {
            Debug.Log("Collision with ball");
            Vector3 paddlePosition = this.transform.position;
            Vector2 contactPoint = collision.GetContact(0).point;

            // look all on paddle position in % left and right or middle
            float offset = paddlePosition.x - contactPoint.x;
            float widthPaddle = collision.otherCollider.bounds.size.x / 2;


            // calcul angle of bounce based on where the ball hits the paddle
            float currentAngle = Vector2.SignedAngle(Vector2.up, ball.RbBall.linearVelocity);
            float bounceAngle = (offset / widthPaddle) * _maxBounceAngle;
            float newAngle = Mathf.Clamp(currentAngle + bounceAngle, -_maxBounceAngle, _maxBounceAngle);

            Quaternion rotation = Quaternion.AngleAxis(newAngle, Vector3.forward);
            ball.RbBall.linearVelocity = rotation * Vector2.up * ball.RbBall.linearVelocity.magnitude;
        }
    }
    #endregion Collision

    #region Lifecycle
    private void Start()
    {
        // verifications of compossant for the singleton camera shake for other levels
        if (_indicationPlayerInput != null)
        {
            _indicationPlayerInput.SetTrigger("PlayAnimation");
        }

        if (_bouncyBallEffect != null)
        {
            _bouncyBallEffect.gameObject.SetActive(false);
        }
    }
  
    private void Update()
    {
        Movement();
        if (GameManager.Instance.BallLost == true)
        {
            ResetPaddle();
        }
    }
    #endregion Lifecycle
    #endregion Methods
}
