using UnityEngine;

[RequireComponent(typeof(Camera))]
public class BreakfastShopBackdrop : MonoBehaviour
{
    [SerializeField] private Texture2D artwork;
    [SerializeField] private SpriteRenderer materialReference;

    private Camera shopCamera;
    private Sprite sprite;
    private Transform backdrop;

    private void Awake()
    {
        if (artwork == null) return;

        shopCamera = GetComponent<Camera>();
        var panel = new GameObject("Breakfast Shop Backdrop", typeof(SpriteRenderer));
        backdrop = panel.transform;
        backdrop.SetParent(transform, false);
        backdrop.localPosition = Vector3.forward * 12f;

        var renderer = panel.GetComponent<SpriteRenderer>();
        if (materialReference != null)
            renderer.sharedMaterial = materialReference.sharedMaterial;
        renderer.sortingOrder = -100;
        renderer.color = new Color(0.63f, 0.63f, 0.63f);

        sprite = Sprite.Create(artwork, new Rect(0f, 0f, artwork.width, artwork.height),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        renderer.sprite = sprite;
        FitToCamera();
    }

    private void LateUpdate()
    {
        if (backdrop != null)
            FitToCamera();
    }

    private void FitToCamera()
    {
        float height = shopCamera.orthographicSize * 2f;
        float scale = Mathf.Max(height / sprite.bounds.size.y, height * shopCamera.aspect / sprite.bounds.size.x);
        backdrop.localScale = new Vector3(scale, scale, 1f);
    }

    private void OnDestroy()
    {
        if (sprite != null)
            Destroy(sprite);
    }
}
