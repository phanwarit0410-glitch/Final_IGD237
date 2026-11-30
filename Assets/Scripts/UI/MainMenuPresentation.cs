using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuPresentation : MonoBehaviour
{
    [SerializeField] private Texture2D artwork;
    [SerializeField] private Button startButton;

    private static readonly Vector2 DesignSize = new(1672f, 941f);
    private static readonly Color Ink = new(0.20f, 0.09f, 0.045f);
    private RectTransform canvasRect;
    private RectTransform stage;

    private void Awake()
    {
        if (artwork == null || startButton == null) return;

        canvasRect = (RectTransform)transform;
        var surround = new GameObject("Menu letterbox", typeof(RectTransform), typeof(Image));
        RectTransform surroundRect = (RectTransform)surround.transform;
        surroundRect.SetParent(canvasRect, false);
        surroundRect.SetAsFirstSibling();
        surroundRect.anchorMin = Vector2.zero;
        surroundRect.anchorMax = Vector2.one;
        surroundRect.offsetMin = surroundRect.offsetMax = Vector2.zero;
        var matte = surround.GetComponent<Image>();
        matte.color = Ink;
        matte.raycastTarget = false;

        var background = new GameObject("Breakfast Diner", typeof(RectTransform), typeof(RawImage));
        stage = (RectTransform)background.transform;
        stage.SetParent(surroundRect, false);
        stage.anchorMin = stage.anchorMax = new Vector2(0.5f, 0.5f);
        stage.sizeDelta = DesignSize;
        RawImage image = background.GetComponent<RawImage>();
        image.texture = artwork;
        image.raycastTarget = false;

        StyleStartButton();
        FitStage();
    }

    private void LateUpdate()
    {
        if (stage != null) FitStage();
    }

    private void FitStage()
    {
        Vector2 area = canvasRect.rect.size;
        float scale = Mathf.Min(area.x / DesignSize.x, area.y / DesignSize.y);
        stage.localScale = new Vector3(scale, scale, 1f);
    }

    private void StyleStartButton()
    {
        var rect = (RectTransform)startButton.transform;
        rect.SetParent(stage, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(408f, -687f);
        rect.sizeDelta = new Vector2(396f, 94f);

        var buttonArt = startButton.targetGraphic as Image;
        if (buttonArt != null)
        {
            buttonArt.sprite = null;
            buttonArt.color = new Color(1f, 0.77f, 0.25f);
            var outline = buttonArt.gameObject.AddComponent<Outline>();
            outline.effectColor = Ink;
            outline.effectDistance = new Vector2(6f, 6f);
            var shadow = buttonArt.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(Ink.r, Ink.g, Ink.b, 0.72f);
            shadow.effectDistance = new Vector2(4f, -10f);
        }

        ColorBlock colors = startButton.colors;
        colors.normalColor = Color.white;
        colors.selectedColor = Color.white;
        colors.highlightedColor = new Color(1f, 1f, 0.83f);
        colors.pressedColor = new Color(0.78f, 0.66f, 0.53f);
        startButton.colors = colors;

        var label = startButton.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.text = "START GAME";
            label.fontStyle = FontStyles.Bold;
            label.fontSize = 48f;
            label.color = Ink;
            label.raycastTarget = false;
        }
    }
}
