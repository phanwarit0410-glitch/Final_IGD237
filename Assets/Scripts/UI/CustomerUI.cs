using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomerUI : MonoBehaviour
{
    [SerializeField] private Image customerImage;
    [SerializeField] private TMP_Text customerName;

    private Sprite generatedPortrait;
    private bool hasShopStage;
    private RectTransform Root => (RectTransform)transform;

    public void DisplayCustomer(CustomerData data)
    {
        customerImage.sprite = data.customerSprite;
        customerImage.enabled = customerImage.sprite != null;
        customerName.text = data.customerName;
    }

    public static CustomerUI Create(TMP_Text orderText, RectTransform shopStage = null)
    {
        var root = new GameObject("Active Customer", typeof(RectTransform), typeof(CustomerUI));
        var view = root.GetComponent<CustomerUI>();
        view.hasShopStage = shopStage != null;
        root.transform.SetParent(view.hasShopStage ? shopStage : orderText.transform.parent, false);
        view.Root.anchorMin = view.Root.anchorMax = new Vector2(0f, 1f);
        view.Root.sizeDelta = new Vector2(128f, 116f);
        view.Root.anchoredPosition = new Vector2(-90f, -122f);

        var portrait = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        portrait.transform.SetParent(root.transform, false);
        view.customerImage = portrait.GetComponent<Image>();
        view.customerImage.rectTransform.sizeDelta = view.hasShopStage ? new Vector2(420f, 410f) : new Vector2(112f, 100f);
        view.customerImage.rectTransform.anchoredPosition = new Vector2(0f, 8f);
        view.customerImage.preserveAspect = true;
        view.customerImage.raycastTarget = false;

        var label = new GameObject("Name", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(root.transform, false);
        var text = label.GetComponent<TextMeshProUGUI>();
        text.font = orderText.font;
        text.fontSize = 17f;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.rectTransform.sizeDelta = new Vector2(128f, 22f);
        text.rectTransform.anchoredPosition = new Vector2(0f, -48f);
        view.customerName = text;
        if (view.hasShopStage) text.enabled = false;
        return view;
    }

    public void Show(CustomerData data, Texture2D atlas)
    {
        Hide();
        gameObject.SetActive(true);
        DisplayCustomer(data);
        if (customerImage.sprite == null && atlas != null)
        {
            int left = atlas.width * data.portraitColumn / 3;
            int right = atlas.width * (data.portraitColumn + 1) / 3;
            generatedPortrait = Sprite.Create(atlas, new Rect(left, 0, right - left, atlas.height),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            customerImage.sprite = generatedPortrait;
            customerImage.enabled = true;
        }
        customerImage.color = Color.white;
    }

    public IEnumerator Walk(bool entering, float seconds)
    {
        float entrance = hasShopStage ? -220f : -90f;
        float counter = hasShopStage ? 570f : 126f;
        float baseline = hasShopStage ? -278f : -122f;
        float from = entering ? entrance : counter;
        float to = entering ? counter : entrance;
        for (float elapsed = 0f; elapsed < seconds; elapsed += Time.deltaTime)
        {
            float progress = elapsed / seconds;
            Root.anchoredPosition = new Vector2(Mathf.Lerp(from, to, progress),
                baseline + Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 4f)) * 5f);
            yield return null;
        }
        Root.anchoredPosition = new Vector2(to, baseline);
    }

    public IEnumerator React(bool correct)
    {
        customerName.text += correct ? "  :)" : "  ?";
        customerImage.color = correct ? new Color(1f, 0.94f, 0.7f) : new Color(0.85f, 0.86f, 1f);
        for (float elapsed = 0f; elapsed < 0.75f; elapsed += Time.deltaTime)
        {
            float wave = Mathf.Sin(elapsed / 0.75f * Mathf.PI * 2f);
            customerImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, wave * (correct ? 8f : 4f));
            yield return null;
        }
        customerImage.rectTransform.localRotation = Quaternion.identity;
    }

    public void Hide()
    {
        if (generatedPortrait != null)
        {
            Destroy(generatedPortrait);
            generatedPortrait = null;
        }
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (generatedPortrait != null)
            Destroy(generatedPortrait);
    }
}
