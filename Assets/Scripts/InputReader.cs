using UnityEngine;
using System;

public class InputReader : MonoBehaviour
{
    private const int LeftMouseButton = 0;

    public event Action<Vector2> Clicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(LeftMouseButton))
        {
            Clicked?.Invoke(Input.mousePosition);
        }
    }
}