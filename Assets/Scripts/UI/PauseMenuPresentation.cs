using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed class PauseMenuPresentation : MonoBehaviour
{
    private static readonly Color Ink = new(0.23f, 0.10f, 0.05f);
    private static readonly Color Sage = new(0.30f, 0.37f, 0.18f);
    private static readonly Color Cream = new(1f, 0.94f, 0.80f);
    private static readonly Color Honey = new(1f, 0.76f, 0.28f);
    private static readonly Vector2 CardSize = new(480f, 406f);

    private RectTransform layout;
    private RectTransform options;
    private RectTransform settings;
    private TMP_Text title;
    private Button openSettings;
    private Slider musicSlider;
    private TMP_FontAsset font;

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
        font = resume.GetComponentInChildren<TMP_Text>(true).font;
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
        Fill("Title ribbon", new Vector2(0, 137), new Vector2(396, 57), Sage);
        title = Element("Pause title", layout, new Vector2(0, 137), new Vector2(370, 52))
            .gameObject.AddComponent<TextMeshProUGUI>();
        title.font = font;
        title.text = "PAUSED";
        title.fontSize = 42;
        title.fontStyle = FontStyles.Bold;
        title.color = Color.white;
        title.alignment = TextAlignmentOptions.Center;
        title.raycastTarget = false;

        for (int i = 0; i < 17; i++)
            Fill("Dotted divider", new Vector2((i - 8) * 22, 96), new Vector2(11, 2), Sage);

        options = Element("Pause actions", layout, Vector2.zero, CardSize);
        settings = Element("Audio settings", layout, Vector2.zero, CardSize);
        var secondary = new Color(1f, 0.975f, 0.91f);
        StyleButton(resume, options, "RESUME", 55, Honey);
        openSettings = CreateButton("Button_AudioSettings", options, "AUDIO SETTINGS", -8, secondary);
        openSettings.onClick.AddListener(OpenAudio);
        StyleButton(restart, options, "RESTART", -71, secondary);
        StyleButton(mainMenu, options, "MAIN MENU", -134, secondary);

        var audio = BreakfastAudio.Instance;
        musicSlider = CreateVolume("Music", 61, audio.MusicVolume, audio.SetMusicVolume);
        CreateVolume("Sound effects", -28, audio.EffectsVolume, audio.SetEffectsVolume);
        Button back = CreateButton("Button_AudioBack", settings, "BACK TO PAUSE", -134, Honey);
        back.onClick.AddListener(CloseAudio);
        settings.gameObject.SetActive(false);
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

    private void StyleButton(Button button, RectTransform parent, string caption, float y, Color color)
    {
        var rect = (RectTransform)button.transform;
        rect.SetParent(parent, false);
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

    private void OpenAudio()
    {
        options.gameObject.SetActive(false);
        settings.gameObject.SetActive(true);
        title.text = "AUDIO";
        EventSystem.current?.SetSelectedGameObject(musicSlider.gameObject);
    }

    private void CloseAudio()
    {
        BreakfastAudio.Instance.SaveVolumes();
        settings.gameObject.SetActive(false);
        options.gameObject.SetActive(true);
        title.text = "PAUSED";
        EventSystem.current?.SetSelectedGameObject(openSettings.gameObject);
    }

    private Button CreateButton(string name, RectTransform parent, string caption, float y, Color color)
    {
        RectTransform rect = Element(name, parent, Vector2.zero, new Vector2(316, 50));
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        CreateLabel("Caption", rect, Vector2.zero, new Vector2(306, 46), 25);
        StyleButton(button, parent, caption, y, color);
        return button;
    }

    private Slider CreateVolume(string name, float y, float value, UnityEngine.Events.UnityAction<float> updateVolume)
    {
        TMP_Text label = CreateLabel(name + " label", settings, new Vector2(-83, y + 9), new Vector2(210, 29), 23);
        label.text = name;
        label.alignment = TextAlignmentOptions.Left;
        TMP_Text percent = CreateLabel(name + " percentage", settings, new Vector2(148, y + 9),
            new Vector2(86, 29), 20);
        percent.alignment = TextAlignmentOptions.Right;
        percent.text = $"{Mathf.RoundToInt(value * 100)}%";

        RectTransform rect = Element(name + " Volume", settings, new Vector2(0, y - 22), new Vector2(376, 37));
        var hitArea = rect.gameObject.AddComponent<Image>();
        hitArea.color = Color.clear;
        var slider = rect.gameObject.AddComponent<Slider>();
        var track = Element("Track", rect, Vector2.zero, new Vector2(376, 12));
        track.gameObject.AddComponent<Image>().color = new Color(0.70f, 0.58f, 0.43f);
        var progress = Element("Progress", track, Vector2.zero, Vector2.zero);
        progress.sizeDelta = Vector2.zero;
        progress.gameObject.AddComponent<Image>().color = Sage;

        var handleArea = Element("Thumb boundary", rect, Vector2.zero, new Vector2(350, 28));
        var handle = Element("Thumb", handleArea, Vector2.zero, new Vector2(26, 28));
        Image thumb = handle.gameObject.AddComponent<Image>();
        thumb.color = Honey;
        var edge = handle.gameObject.AddComponent<Outline>();
        edge.effectColor = Ink;
        edge.effectDistance = new Vector2(2, 2);
        slider.fillRect = progress;
        slider.handleRect = handle;
        slider.targetGraphic = thumb;
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged.AddListener(amount =>
        {
            updateVolume(amount);
            percent.text = $"{Mathf.RoundToInt(amount * 100)}%";
        });
        return slider;
    }

    private TMP_Text CreateLabel(string name, RectTransform parent, Vector2 position, Vector2 size, float fontSize)
    {
        var label = Element(name, parent, position, size).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = Ink;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        return label;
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
