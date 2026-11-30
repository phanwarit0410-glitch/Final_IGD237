using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UpgradeShopUI : MonoBehaviour
{
    private static readonly Color Ink = new(0.24f, 0.11f, 0.055f);
    private static readonly Color Cream = new(1f, 0.94f, 0.80f);
    private static readonly Color Honey = new(1f, 0.74f, 0.29f);
    private static readonly Vector2 DesignSize = new(790f, 480f);

    private RectTransform viewport;
    private RectTransform frame;
    private GameObject overlay;
    private TMP_FontAsset font;
    private TMP_Text resultWallet;
    private TMP_Text shopWallet;
    private readonly Button[] itemButtons = new Button[3];

    public static UpgradeShopUI Create(GameObject panel, TMP_FontAsset fontAsset)
    {
        var shop = panel.AddComponent<UpgradeShopUI>();
        shop.font = fontAsset;
        shop.Build();
        return shop;
    }

    public void RefreshWallet()
    {
        BreakfastProgress progress = BreakfastProgress.Current;
        resultWallet.text = $"BANK   {progress.Money} coins   ·   {progress.Points} points   ·   BEST {progress.HighScore}";
        shopWallet.text = $"{progress.Money} COINS   ·   {progress.Points} POINTS";
    }

    private void LateUpdate()
    {
        Vector2 size = viewport.rect.size;
        float scale = Mathf.Min(1f, size.x / DesignSize.x, size.y / DesignSize.y);
        frame.localScale = Vector3.one * scale;
    }

    private void Build()
    {
        viewport = (RectTransform)transform;
        var previousChildren = new RectTransform[viewport.childCount];
        for (int i = 0; i < previousChildren.Length; i++)
            previousChildren[i] = (RectTransform)viewport.GetChild(i);

        frame = AddRect("Result Layout", viewport, 0f, 0f, DesignSize.x, DesignSize.y);
        foreach (RectTransform child in previousChildren)
            child.SetParent(frame, false);

        RectTransform restart = (RectTransform)frame.Find("Button_ResultRestart");
        RectTransform menu = (RectTransform)frame.Find("Button_ResultMainMenu");
        restart.anchoredPosition = new Vector2(-225f, -195f);
        menu.anchoredPosition = new Vector2(225f, -195f);

        resultWallet = Label("Bank Total", frame, 0, -132, 730, 40, 23, Color.white);
        Button shop = ButtonAt("Open Upgrade Shop", frame, 0, -195, 200, 55, Honey, "SHOP");
        shop.onClick.AddListener(Open);

        overlay = AddRect("Upgrade Shop", frame, 0, 0, 780, 470).gameObject;
        var shopRect = (RectTransform)overlay.transform;
        Image background = overlay.AddComponent<Image>();
        background.color = Ink;
        AddRect("Shop surface", shopRect, 0, 0, 766, 456).gameObject.AddComponent<Image>().color = Cream;
        Label("Shop heading", shopRect, 0, 170, 680, 60, 44, Ink).text = "BREAKFAST SHOP";
        shopWallet = Label("Shop wallet", shopRect, 0, 117, 680, 35, 25, Ink);

        AddItem(BreakfastUpgrade.BluePlate, "BLUE PLATE", "Serve on blue porcelain.", 48);
        AddItem(BreakfastUpgrade.OrderChecklist, "ORDER CHECKLIST", "Marks quantities and flags extra food.", -41);
        AddItem(BreakfastUpgrade.UndoIngredient, "UNDO PLACEMENT", "Remove the last ingredient once per order.", -130);

        Button back = ButtonAt("Close Upgrade Shop", shopRect, 0, -198, 215, 45, Honey, "BACK TO RESULTS");
        back.onClick.AddListener(() => overlay.SetActive(false));
        overlay.SetActive(false);
        RefreshWallet();
    }

    private void AddItem(BreakfastUpgrade upgrade, string title, string description, float y)
    {
        var parent = (RectTransform)overlay.transform;
        AddRect(title + " card", parent, 0, y, 695, 76).gameObject.AddComponent<Image>().color =
            new Color(0.96f, 0.86f, 0.66f);
        Label(title, parent, -135, y + 13f, 385, 33, 25, Ink, TextAlignmentOptions.Left).text = title;
        Label(title + " description", parent, -135, y - 15f, 385, 31, 19, Ink,
            TextAlignmentOptions.Left).text = description;
        Button button = ButtonAt(title + " action", parent, 232, y, 195, 48, Honey, "");
        itemButtons[(int)upgrade] = button;
        button.onClick.AddListener(() =>
        {
            BreakfastProgress progress = BreakfastProgress.Current;
            if (upgrade == BreakfastUpgrade.BluePlate && progress.Owns(upgrade))
                progress.TogglePlate();
            else if (!progress.TryUnlock(upgrade))
                return;

            progress.Save();
            RefreshItems();
        });
    }

    private void Open()
    {
        RefreshItems();
        overlay.SetActive(true);
    }

    private void RefreshItems()
    {
        RefreshWallet();
        BreakfastProgress progress = BreakfastProgress.Current;
        for (int i = 0; i < itemButtons.Length; i++)
        {
            var upgrade = (BreakfastUpgrade)i;
            Button button = itemButtons[i];
            TMP_Text caption = button.GetComponentInChildren<TMP_Text>(true);
            bool bluePlate = upgrade == BreakfastUpgrade.BluePlate;
            bool owned = progress.Owns(upgrade);
            button.interactable = owned ? bluePlate : progress.CanUnlock(upgrade);
            caption.text = owned
                ? bluePlate ? (progress.BluePlateEquipped ? "USE CLASSIC" : "EQUIP BLUE") : "UNLOCKED"
                : $"{(bluePlate ? "BUY" : "TRADE")} {BreakfastProgress.Price(upgrade)}";
        }
    }

    private Button ButtonAt(string objectName, RectTransform parent, float x, float y, float width, float height,
        Color color, string caption)
    {
        RectTransform rect = AddRect(objectName, parent, x, y, width, height);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Label("Caption", rect, 0, 0, width - 10f, height - 8f, 23, Ink).text = caption;
        return button;
    }

    private TMP_Text Label(string objectName, RectTransform parent, float x, float y, float width, float height,
        float size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var text = AddRect(objectName, parent, x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    private static RectTransform AddRect(string objectName, RectTransform parent, float x, float y,
        float width, float height)
    {
        var rect = new GameObject(objectName, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }
}
