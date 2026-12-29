using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(1000)] // make this LateUpdate the lastest to update
public class SkyParallax : MonoBehaviour
{
    [Header("Height transitions")]
    [SerializeField] private float _cloudsOnlyY = 20f;
    [SerializeField] private float _starsOnlyY = 80f;

    [Header("Stars")]
    [SerializeField] private int _starCount = 60;

    [Header("Clouds")]
    [SerializeField] private Sprite[] _cloudSprites;
    [SerializeField] private int _cloudCount = 8;

    [SerializeField] private int _sortingOrder = -1;
    [SerializeField] private float _margin = 3f;

    private class SkyDecoration
    {
        public SpriteRenderer renderer;
        public float depth;
        public float baseAlpha;
        public bool isStar;
    }

    private List<SkyDecoration> _decorations = new();
    private Camera _camera;
    private Vector3 _lastCameraPosition;

    private void Start()
    {
        _camera = Camera.main;
        _lastCameraPosition = _camera.transform.position;

        // Configure star pixel
        Texture2D texture = new(1, 1) {filterMode = FilterMode.Point};
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        Sprite pixel = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 1f);

        for (int i = 0; i < _starCount; i++)
        {
            Create(pixel, Random.Range(0.05f, 0.12f), Random.Range(0.03f, 0.15f), Random.Range(0.4f, 1f), true);
        }

        if (_cloudSprites == null || _cloudSprites.Length == 0) return;

        for (int i = 0; i < _cloudCount; i++)
        {
            Sprite sprite = _cloudSprites[Random.Range(0, _cloudSprites.Length)];
            float depth = Random.Range(0.3f, 0.7f);
            Create(sprite, depth * 2f, depth, depth + 0.3f, false);
        }
    }

    private void Create(Sprite sprite, float scale, float depth, float alpha, bool isStar)
    {
        GameObject obj = new(isStar ? "Star" : "Cloud");
        obj.transform.SetParent(transform);
        obj.transform.localScale = Vector3.one * scale;

        Vector2 half = HalfSize();
        Vector3 cameraPosition = _camera.transform.position;
        obj.transform.position = new Vector3(cameraPosition.x + Random.Range(-half.x, half.x), cameraPosition.y + Random.Range(-half.y, half.y), 0f);

        SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = _sortingOrder;

        _decorations.Add(new SkyDecoration{renderer = spriteRenderer, depth = depth, baseAlpha = alpha, isStar = isStar});
    }

    private Vector2 HalfSize()
    {
        float height = _camera.orthographicSize;
        // Adds a small margin to disappear out camera
        return new Vector2(height * _camera.aspect + _margin, height + _margin);
    }

    private void LateUpdate()
    {
        Vector3 cameraPosition = _camera.transform.position;
        Vector3 delta = cameraPosition - _lastCameraPosition;
        _lastCameraPosition = cameraPosition;

        Vector2 half = HalfSize();
        float darkness = Mathf.InverseLerp(_cloudsOnlyY, _starsOnlyY, cameraPosition.y);

        foreach (SkyDecoration decoration in _decorations)
        {
            Transform decorationTransform = decoration.renderer.transform;
            Vector3 position = decorationTransform.position + delta * (1f - decoration.depth);

            position.x = cameraPosition.x - half.x + Mathf.Repeat(position.x - cameraPosition.x + half.x, half.x * 2f);
            position.y = cameraPosition.y - half.y + Mathf.Repeat(position.y - cameraPosition.y + half.y, half.y * 2f);
            position.z = 0f;
            decorationTransform.position = position;

            float visibility = decoration.isStar ? darkness : 1f - darkness;
            decoration.renderer.color = new Color(1f, 1f, 1f, decoration.baseAlpha * visibility);
        }
    }
}