using UnityEngine;

public class CubePhysicsForcer : MonoBehaviour
{
    private const float MinDirectionMagnitude = 0.1f;
    private const float MinCubeSize = 0.3f;
    private const float MinTorque = -5f;
    private const float MaxTorque = 5f;
    private const float DistancePower = 2f;
    private const float SplitExplosionForceMultiplier = 2f;
    private const float ZeroValue = 0f;
    private const float OneValue = 1f;
    private const float SizeFactorDivisor = 1f;

    [SerializeField] private float _minExplosionForce = 3f;
    [SerializeField] private float _maxExplosionForce = 8f;

    [SerializeField] private float _baseExplosionRadius = 2f;
    [SerializeField] private float _explosionForceMultiplier = 10f;

    [SerializeField] private float _minCubeSize = MinCubeSize;
    [SerializeField] private float _torqueRangeMin = MinTorque;
    [SerializeField] private float _torqueRangeMax = MaxTorque;

    public void ApplyForcesToCubes(DividableCube[] cubes, Vector3 explosionCenter)
    {
        foreach (DividableCube cube in cubes)
        {
            if (cube != null && cube.TryGetComponent(out Rigidbody rigidbody))
            {
                ApplyExplosionForceToCube(rigidbody, explosionCenter, cube.Size);
            }
        }
    }

    public void ApplyExplosionToNearbyCubes(Vector3 explosionCenter, float cubeSize, bool isSplitExplosion = false)
    {
        float explosionRadius = CalculateExplosionRadius(cubeSize);
        float explosionForce = CalculateExplosionForce(cubeSize, isSplitExplosion);

        Collider[] colliders = Physics.OverlapSphere(explosionCenter, explosionRadius);

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent(out DividableCube cube) && collider.TryGetComponent(out Rigidbody rigidbody))
            {
                float distance = Vector3.Distance(collider.transform.position, explosionCenter);
                ApplyExplosionForceToCube(rigidbody, explosionCenter, cube.Size, distance, explosionRadius, explosionForce, isSplitExplosion);
            }
        }
    }

    private void ApplyExplosionForceToCube(Rigidbody rigidbody, Vector3 explosionCenter, float cubeSize,
                                         float distance = ZeroValue, float explosionRadius = ZeroValue, float customForce = ZeroValue, bool isSplitExplosion = false)
    {
        Vector3 direction = (rigidbody.transform.position - explosionCenter).normalized;

        if (direction.magnitude < MinDirectionMagnitude)
            direction = Random.onUnitSphere;

        float force = CalculateForce(distance, explosionRadius, customForce, isSplitExplosion);
        rigidbody.AddForce(direction * force, ForceMode.Impulse);

        ApplyRandomTorque(rigidbody);
    }

    private float CalculateForce(float distance, float explosionRadius, float customForce, bool isSplitExplosion)
    {
        if (distance > ZeroValue && explosionRadius > ZeroValue)
        {
            float normalizedDistance = Mathf.Clamp01(distance / explosionRadius);
            float distanceFactor = OneValue - Mathf.Pow(normalizedDistance, DistancePower);
            float force = customForce * distanceFactor;

            float maxForce = isSplitExplosion ? _maxExplosionForce : _maxExplosionForce * SplitExplosionForceMultiplier;
            return Mathf.Min(force, maxForce);
        }

        return Random.Range(_minExplosionForce, _maxExplosionForce);
    }

    private void ApplyRandomTorque(Rigidbody rigidbody)
    {
        Vector3 randomTorque = new Vector3(
            Random.Range(_torqueRangeMin, _torqueRangeMax),
            Random.Range(_torqueRangeMin, _torqueRangeMax),
            Random.Range(_torqueRangeMin, _torqueRangeMax)
        );

        rigidbody.AddTorque(randomTorque, ForceMode.Impulse);
    }

    private float CalculateExplosionRadius(float cubeSize)
    {
        float sizeFactor = Mathf.Max(cubeSize, _minCubeSize);

        return _baseExplosionRadius * (SizeFactorDivisor / sizeFactor);
    }

    private float CalculateExplosionForce(float cubeSize, bool isSplitExplosion)
    {
        float baseForce = isSplitExplosion ? _minExplosionForce : _maxExplosionForce;
        float sizeFactor = Mathf.Max(cubeSize, _minCubeSize);

        return baseForce * _explosionForceMultiplier * (SizeFactorDivisor / sizeFactor);
    }

    public void SetForceRange(float min, float max)
    {
        _minExplosionForce = min;
        _maxExplosionForce = max;
    }
}