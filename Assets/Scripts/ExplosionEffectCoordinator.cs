using UnityEngine;

public class ExplosionEffectCoordinator : MonoBehaviour
{
    private const float VolumeMultiplier = 2f;

    [SerializeField] private VisualEffect _visualEffect;
    [SerializeField] private AudioEffect _audioEffect;

    public void PlayExplosionEffects(Vector3 position, float explosionScale)
    {
        float volume = CalculateVolumeFromScale(explosionScale);

        _visualEffect?.PlayExplosionEffect(position, explosionScale);
        _audioEffect?.PlayExplosionSound(position, volume);
    }

    private float CalculateVolumeFromScale(float scale)
    {
        return Mathf.Clamp01(scale * VolumeMultiplier);
    }
}