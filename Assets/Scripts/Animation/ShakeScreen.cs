using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ShackingCamera : MonoBehaviour
{
    // inspiration : https://www.youtube.com/watch?v=-KjlKXTRAT4
    #region Fields
    private static ShackingCamera _instance;
    [SerializeField] private float _duration = 0.5f;
    #endregion Fields

    #region Methods
    private void Update()
    {
        if (GameManager.Instance.IsShaking == false)
        {
            StartCoroutine(Shake());
            GameManager.Instance.IsShaking = true;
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
    #endregion Methods
}
