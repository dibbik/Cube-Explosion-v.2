using UnityEngine;

public class AudioEffect : MonoBehaviour
{
    [SerializeField] private AudioSource _explosionAudioSource;
    [SerializeField] private AudioClip _explosionSound;
    [SerializeField] private float _minPitch = 0.9f;
    [SerializeField] private float _maxPitch = 1.1f;

    private void Start()
    {
        if (_explosionAudioSource != null)
        {
            _explosionAudioSource.playOnAwake = false;
            _explosionAudioSource.Stop();
        }
    }

    public void PlayExplosionSound(Vector3 position, float volumeScale = 1f)
    {
        if (_explosionAudioSource != null && _explosionSound != null)
        {
            PlaySpatialSound(position, volumeScale);
        }
    }

    private void PlaySpatialSound(Vector3 position, float volumeScale)
    {
        _explosionAudioSource.transform.position = position;
        _explosionAudioSource.pitch = Random.Range(_minPitch, _maxPitch);
        _explosionAudioSource.volume = volumeScale;
        _explosionAudioSource.PlayOneShot(_explosionSound);
    }
}