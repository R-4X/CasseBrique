using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ShackingCamera : MonoBehaviour
{
    // inspiration : https://www.youtube.com/watch?v=-KjlKXTRAT4

    private static ShackingCamera _instance;


    [SerializeField] public float _duration = 0.5f; 
    private bool _isShaking = false;

    public static ShackingCamera Instance { get => _instance; set => _instance = value; }
    public bool IsShaking { get => _isShaking; set => _isShaking = value; }

    public void Shaking()
    {
            if (IsShaking == false)
            {
                StartCoroutine(Shake());
                IsShaking = true;
            }
        }

    private IEnumerator Shake()
    {
        Vector3 originalPosition = transform.position;
        float elapsed = 0.0f;
        while (elapsed < _duration)
        {
            float x = Random.Range(-0.2f, 0.2f);
            float y = Random.Range(-0.2f, 0.2f);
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


    private IEnumerator ShakeSuccess()
    {
        Vector3 originalPosition = transform.position;
        float elapsed = 0.0f;
        while (elapsed < _duration)
        {
            float x =  0.2f;
            float y = 0.1f;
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
}
