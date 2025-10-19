using UnityEngine;

public class CubeDivisionCoordinator : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private CubeRaycaster _cubeRaycaster;
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private CubePhysicsForcer _physicsForcer;
    [SerializeField] private ExplosionEffectCoordinator _explosionEffects;

    private void Start()
    {
        if (_inputReader == null || _cubeRaycaster == null || _cubeSpawner == null || _physicsForcer == null)
        {
            Debug.LogError("¬се зависимости должны быть назначены!", this);
            return;
        }

        _inputReader.Clicked += _cubeRaycaster.HandleClick;
        _cubeRaycaster.CubeClicked += HandleCubeClick;
    }

    private void HandleCubeClick(DividableCube clickedCube)
    {
        Vector3 explosionCenter = clickedCube.transform.position;
        float cubeSize = clickedCube.Scale.magnitude;

        if (clickedCube.CanSplit())
        {
            DividableCube[] newCubes = _cubeSpawner.Split(clickedCube);

            if (newCubes.Length > 0)
            {
                _physicsForcer.ApplyForcesToCubes(newCubes, explosionCenter);
            }
        }
        else
        {
            _explosionEffects?.PlayExplosionEffects(explosionCenter, cubeSize);
            _physicsForcer.ApplyExplosionToNearbyCubes(explosionCenter, cubeSize, false);
        }

        _cubeSpawner.Destroy(clickedCube);
    }

    private void OnDestroy()
    {
        if (_inputReader != null)
            _inputReader.Clicked -= _cubeRaycaster.HandleClick;

        if (_cubeRaycaster != null)
            _cubeRaycaster.CubeClicked -= HandleCubeClick;
    }
}