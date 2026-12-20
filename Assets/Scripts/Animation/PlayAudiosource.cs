using UnityEngine;

public class PlayAudioSource : MonoBehaviour
{
    #region properties fields
    [Header("Sound")]
    [SerializeField] private AudioClip _creditSound;
    [SerializeField] private AudioClip _levelSound;
    [SerializeField] private AudioClip _quitSound;
    [SerializeField] private AudioClip _hoverSound;
    [SerializeField] private AudioSource _audioSourceReference;
    #endregion properties fields

    #region Methods
    private void PlayCreditsSound()
    {
        _audioSourceReference.PlayOneShot(_creditSound);
    }

    private void PlayLevelSound()
    {
        _audioSourceReference.PlayOneShot(_levelSound);
    }

    private void PlayQuitSound()
    {
        _audioSourceReference.PlayOneShot(_quitSound);
    }

    private void HoverButton()
    {
        _audioSourceReference.PlayOneShot(_hoverSound);
    }

    #endregion Methods
}
