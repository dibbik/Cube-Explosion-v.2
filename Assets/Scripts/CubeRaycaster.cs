using UnityEngine;
using System;

public class CubeRaycaster : MonoBehaviour
{
    private const int LeftMouseButton = 0;

    [SerializeField] private Camera _mainCamera;

    public event Action<DividableCube> CubeClicked;

    private void Start()
    {
        if (_mainCamera == null)
            _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(LeftMouseButton))
        {
            TryClickCube(Input.mousePosition);
        }
    }

    private void TryClickCube(Vector2 screenPosition)
    {
        if (_mainCamera == null)
            return;

        Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.TryGetComponent(out DividableCube cube))
        {
            CubeClicked?.Invoke(cube);
        }
    }

    public void HandleClick(Vector2 screenPosition)
    {
        TryClickCube(screenPosition);
    }
}