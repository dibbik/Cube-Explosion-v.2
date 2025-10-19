using UnityEngine;
using System;
using System.Collections.Generic;

public class CubeSpawner : MonoBehaviour
{
    private const float SplitChanceReduction = 0.5f;
    private const float MinDirectionMagnitude = 0.1f;
    private const int MinSplitCubesCount = 2;
    private const int MaxSplitCubesCount = 6;
    private const float InitialSplitChance = 1f;
    private const float PositionOffsetXZ = 0.5f;
    private const float PositionOffsetYMin = -0.2f;
    private const float PositionOffsetYMax = 0.5f;
    private const float SpawnAreaMinXZ = -8f;
    private const float SpawnAreaMaxXZ = 8f;
    private const float SpawnAreaMinY = 2f;
    private const float SpawnAreaMaxY = 8f;
    private const float ScaleDivider = 2f;

    [SerializeField] private DividableCube _cubePrefab;
    [SerializeField] private int _initialCubesCount = 5;
    [SerializeField] private CubePhysicsForcer _physicsForcer;

    private List<DividableCube> _activeCubes = new List<DividableCube>();

    public event Action<DividableCube> CubeCreated;
    public event Action<DividableCube> CubeDestroyed;

    public int ActiveCubeCount => _activeCubes.Count;

    private void Start()
    {
        if (_cubePrefab == null)
        {
            Debug.LogError("Префаб куба не назначен!", this);
            return;
        }

        CreateInitialCubes();
    }

    public DividableCube Create(Vector3 position, Vector3 scale, Color color, float splitChance)
    {
        DividableCube cube = Instantiate(_cubePrefab, position, Quaternion.identity);
        cube.Init(color, scale, splitChance);

        _activeCubes.Add(cube);
        CubeCreated?.Invoke(cube);

        return cube;
    }

    public void Destroy(DividableCube cube)
    {
        if (cube != null)
        {
            _activeCubes.Remove(cube);
            CubeDestroyed?.Invoke(cube);
            Destroy(cube.gameObject);
        }
    }

    public DividableCube[] Split(DividableCube originalCube)
    {
        int newCubesCount = UnityEngine.Random.Range(MinSplitCubesCount, MaxSplitCubesCount + 1);

        DividableCube[] newCubes = new DividableCube[newCubesCount];

        for (int i = 0; i < newCubesCount; i++)
        {
            Vector3 newScale = GetSplitScale(originalCube.Scale);
            Color newColor = UnityEngine.Random.ColorHSV();
            float newSplitChance = GetSplitChance(originalCube.SplitChance);

            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-PositionOffsetXZ, PositionOffsetXZ),
                UnityEngine.Random.Range(PositionOffsetYMin, PositionOffsetYMax),
                UnityEngine.Random.Range(-PositionOffsetXZ, PositionOffsetXZ)
            );

            Vector3 newPosition = originalCube.transform.position + randomOffset;
            newCubes[i] = Create(newPosition, newScale, newColor, newSplitChance);
        }

        return newCubes;
    }

    private void CreateInitialCubes()
    {
        for (int i = 0; i < _initialCubesCount; i++)
        {
            Vector3 randomPos = new Vector3(
                UnityEngine.Random.Range(SpawnAreaMinXZ, SpawnAreaMaxXZ),
                UnityEngine.Random.Range(SpawnAreaMinY, SpawnAreaMaxY),
                UnityEngine.Random.Range(SpawnAreaMinXZ, SpawnAreaMaxXZ)
            );

            Create(randomPos, Vector3.one, UnityEngine.Random.ColorHSV(), InitialSplitChance);
        }
    }

    private Vector3 GetSplitScale(Vector3 originalScale) => originalScale / ScaleDivider;

    private Color GetSplitColor() => UnityEngine.Random.ColorHSV();

    private float GetSplitChance(float originalSplitChance) => originalSplitChance * SplitChanceReduction;
}