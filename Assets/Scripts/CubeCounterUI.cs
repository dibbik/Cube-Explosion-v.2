using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class CubeCounterUI : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    private Text _cubeCountText;

    private void Awake()
    {
        _cubeCountText = GetComponent<Text>();
    }

    private void Start()
    {
        if (_cubeSpawner == null)
        {
            Debug.LogError("CubeSpawner не назначен! Назначьте через Inspector.", this);
            return;
        }

        _cubeSpawner.CubeCreated += OnCubeCountChanged;
        _cubeSpawner.CubeDestroyed += OnCubeCountChanged;
        UpdateCounter();
    }

    private void OnCubeCountChanged(DividableCube cube) => UpdateCounter();

    private void UpdateCounter()
    {
        if (_cubeCountText != null && _cubeSpawner != null)
        {
            int count = _cubeSpawner.ActiveCubeCount;
            _cubeCountText.text = $"Кубы: {count}";
        }
    }

    private void OnDestroy()
    {
        if (_cubeSpawner != null)
        {
            _cubeSpawner.CubeCreated -= OnCubeCountChanged;
            _cubeSpawner.CubeDestroyed -= OnCubeCountChanged;
        }
    }
}