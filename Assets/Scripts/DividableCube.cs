using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]

public class DividableCube : MonoBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;

    public float SplitChance { get; private set; }
    public Vector3 Scale { get; private set; }
    public Color CubeColor { get; private set; }
    public float Size => Scale.magnitude;

    private void Awake()
    {
        if (_meshRenderer == null)
            _meshRenderer = GetComponent<MeshRenderer>();
    }

    public void Init(Color cubeColor, Vector3 cubeScale, float cubeSplitChance)
    {
        CubeColor = cubeColor;
        Scale = cubeScale;
        SplitChance = cubeSplitChance;

        if (_meshRenderer != null)
        {
            _meshRenderer.material = new Material(_meshRenderer.material)
            {
                color = CubeColor
            };
        }

        transform.localScale = Scale;
    }

    public bool CanSplit() => Random.value <= SplitChance;
}