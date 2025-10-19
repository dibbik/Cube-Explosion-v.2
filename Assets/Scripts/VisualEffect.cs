using UnityEngine;

public class VisualEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem _explosionParticles;
    [SerializeField] private Light _explosionLight;
    [SerializeField] private float _lightDuration = 0.2f;

    private void Start()
    {
        if (_explosionParticles != null)
        {
            var main = _explosionParticles.main;
            main.playOnAwake = false;
            _explosionParticles.Stop();
        }

        if (_explosionLight != null)
        {
            _explosionLight.enabled = false;
        }
    }

    public void PlayExplosionEffect(Vector3 position, float scale)
    {
        if (_explosionParticles != null)
        {
            PlayParticleEffect(position, scale);
        }

        if (_explosionLight != null)
        {
            PlayLightEffect(position);
        }
    }

    private void PlayParticleEffect(Vector3 position, float scale)
    {
        transform.position = position;

        var main = _explosionParticles.main;
        main.startSizeMultiplier = scale;
        _explosionParticles.Play();
    }

    private void PlayLightEffect(Vector3 position)
    {
        _explosionLight.transform.position = position;
        _explosionLight.enabled = true;
        Invoke(nameof(DisableLight), _lightDuration);
    }

    private void DisableLight()
    {
        if (_explosionLight != null)
            _explosionLight.enabled = false;
    }
}