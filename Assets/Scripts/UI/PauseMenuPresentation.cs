using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PauseMenuPresentation : MonoBehaviour
{
    private static readonly Color Ink = new(0.23f, 0.10f, 0.05f);
    private static readonly Color Sage = new(0.30f, 0.37f, 0.18f);
    private static readonly Color Cream = new(1f, 0.94f, 0.80f);
    private static readonly Color Honey = new(1f, 0.76f, 0.28f);
    private static readonly Vector2 CardSize = new(480f, 355f);

    private RectTransform layout;

    public static void Decorate(GameObject pausePanel)
    {
        var view = pausePanel.AddComponent<PauseMenuPresentation>();
        view.Build();
    }

    private void Build()
    {
        var parent = (RectTransform)transform;
        Button resume = parent.Find("Button_Resume").GetComponent<Button>();
        Button restart = parent.Find("Button_Restart").GetComponent<Button>();
        Button mainMenu = parent.Find("Button_MainMenu").GetComponent<Button>();
        TMP_FontAsset font = resume.GetComponentInChildren<TMP_Text>(true).font;
        var scrim = GetComponent<Image>();
        if (scrim != null)
        {
            scrim.sprite = null;
            scrim.color = new Color(0.16f, 0.075f, 0.035f, 0.72f);
            scrim.raycastTarget = true;
        }

        layout = Element("Pause card", parent, Vector2.zero, CardSize);
        Fill("Shadow", new Vector2(5, -6), CardSize, new Color(0.11f, 0.05f, 0.025f, 0.88f));
        Fill("Brown edge", Vector2.zero, CardSize, Ink);
        Fill("Golden border", Vector2.zero, CardSize - new Vector2(8, 8), new Color(0.84f, 0.68f, 0.42f));
        Fill("Paper", Vector2.zero, CardSize - new Vector2(18, 18), Cream);
        Fill("Title ribbon", new Vector2(0, 113), new Vector2(396, 57), Sage);
        var title = Element("Pause title", layout, new Vector2(0, 113), new Vector2(370, 52))
            .gameObject.AddComponent<TextMeshProUGUI>();
        title.font = font;
        title.text = "PAUSED";
        title.fontSize = 42;
        title.fontStyle = FontStyles.Bold;
        title.color = Color.white;
        title.alignment = TextAlignmentOptions.Center;
        title.raycastTarget = false;

        for (int i = 0; i < 17; i++)
            Fill("Dotted divider", new Vector2((i - 8) * 22, 73), new Vector2(11, 2), Sage);

        StyleButton(resume, "RESUME", 29, Honey);
        StyleButton(restart, "RESTART", -35, new Color(1f, 0.975f, 0.91f));
        StyleButton(mainMenu, "MAIN MENU", -99, new Color(1f, 0.975f, 0.91f));
        Fit();
    }

    private void OnEnable() => Fit();

    private void LateUpdate() => Fit();

    private void Fit()
    {
        if (layout == null) return;

        Vector2 area = ((RectTransform)transform).rect.size;
        float scale = Mathf.Min(1f, (area.x - 24f) / CardSize.x, (area.y - 24f) / CardSize.y);
        layout.localScale = Vector3.one * Mathf.Max(0f, scale);
    }

    private void StyleButton(Button button, string caption, float y, Color color)
    {
        var rect = (RectTransform)button.transform;
        rect.SetParent(layout, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(316, 50);
        var image = (Image)button.targetGraphic;
        image.sprite = null;
        image.color = color;
        var outline = button.gameObject.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(2, 2);

        ColorBlock states = button.colors;
        states.normalColor = states.selectedColor = Color.white;
        states.highlightedColor = new Color(1f, 0.97f, 0.82f);
        states.pressedColor = new Color(0.84f, 0.74f, 0.57f);
        button.colors = states;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        label.text = caption;
        label.color = Ink;
        label.fontSize = 25;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    private void Fill(string objectName, Vector2 position, Vector2 size, Color color)
    {
        var image = Element(objectName, layout, position, size).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private static RectTransform Element(string objectName, RectTransform parent, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(objectName, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }
}
