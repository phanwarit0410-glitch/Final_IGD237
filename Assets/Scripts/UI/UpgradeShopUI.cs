using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UpgradeShopUI : MonoBehaviour
{
    private static readonly Color Ink = new(0.24f, 0.11f, 0.055f);
    private static readonly Color Cream = new(1f, 0.94f, 0.80f);
    private static readonly Color Honey = new(1f, 0.74f, 0.29f);
    private static readonly Color Sage = new(0.31f, 0.37f, 0.18f);
    private static readonly Color SoftPaper = new(1f, 0.975f, 0.90f);
    private static readonly Color Caramel = new(0.81f, 0.65f, 0.39f);
    private static readonly Vector2 DesignSize = new(820f, 500f);

    private RectTransform viewport;
    private RectTransform frame;
    private RectTransform receipt;
    private GameObject overlay;
    private TMP_FontAsset font;
    private Sprite platePreview;
    private TMP_Text resultWallet;
    private TMP_Text shopWallet;
    private readonly Button[] itemButtons = new Button[3];

    public static UpgradeShopUI Create(GameObject panel, TMP_FontAsset fontAsset, Sprite preview)
    {
        var shop = panel.AddComponent<UpgradeShopUI>();
        shop.font = fontAsset;
        shop.platePreview = preview;
        shop.Build();
        return shop;
    }

    public void RefreshWallet()
    {
        BreakfastProgress progress = BreakfastProgress.Current;
        resultWallet.text = $"{progress.Money} coins     ·     {progress.Points} points     ·     Best score {progress.HighScore}";
        shopWallet.text = $"{progress.Money} COINS     ·     {progress.Points} POINTS";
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

        var scrim = viewport.GetComponent<Image>();
        if (scrim != null) scrim.color = new Color(0.15f, 0.07f, 0.035f, 0.78f);

        frame = AddRect("Result Layout", viewport, 0, 0, DesignSize.x, DesignSize.y);
        receipt = AddRect("Breakfast Receipt Panel", frame, 0, 0, DesignSize.x, DesignSize.y);
        PaperFrame(receipt, 750, 462);
        ReceiptRibbon(receipt);
        foreach (RectTransform child in previousChildren)
            child.SetParent(receipt, false);

        TMP_Text heading = RepositionText("Text_ResultTitle", 0, 122, 660, 62, 45, Ink);
        heading.text = "Breakfast Receipt";
        Rule(receipt, 52);
        Rule(receipt, -69);

        ResultStat("Text_FinalScore", "ROUND SCORE", -225, Honey);
        ResultStat("Text_FinalMoney", "COINS EARNED", 0, new Color(0.91f, 0.72f, 0.41f));
        ResultStat("Text_SuccessfulOrders", "ORDERS SERVED", 225, Sage);

        Card("Wallet strip", receipt, 0, -111, 660, 56, Sage);
        resultWallet = Label("Bank Total", receipt, 0, -111, 640, 36, 23, Color.white);

        StyleResultButton("Button_ResultRestart", -220, "PLAY AGAIN", Cream);
        StyleResultButton("Button_ResultMainMenu", 220, "MAIN MENU", Cream);
        Button shop = ButtonAt("Open Upgrade Shop", receipt, 0, -181, 203, 52, Honey, "SHOP");
        shop.onClick.AddListener(Open);

        overlay = AddRect("Upgrade Shop", frame, 0, 0, 800, 480).gameObject;
        var shopRect = (RectTransform)overlay.transform;
        PaperFrame(shopRect, 800, 480);
        Card("Shop heading panel", shopRect, 0, 166, 740, 101, Sage);
        Label("Shop heading", shopRect, 0, 183, 700, 57, 43, Color.white).text = "Breakfast Shop";
        shopWallet = Label("Shop wallet", shopRect, 0, 139, 680, 35, 23, Cream);

        AddItem(BreakfastUpgrade.BluePlate, "BLUE PLATE", "Serve on blue porcelain.", 64);
        AddItem(BreakfastUpgrade.OrderChecklist, "ORDER CHECKLIST", "Marks quantities and flags extra food.", -26);
        AddItem(BreakfastUpgrade.UndoIngredient, "UNDO PLACEMENT", "Remove the last ingredient once per order.", -116);

        Button back = ButtonAt("Close Upgrade Shop", shopRect, 0, -197, 245, 48, Honey, "BACK TO RESULTS");
        back.onClick.AddListener(() =>
        {
            overlay.SetActive(false);
            receipt.gameObject.SetActive(true);
        });
        overlay.SetActive(false);
        RefreshWallet();
    }

    private void PaperFrame(RectTransform parent, float width, float height)
    {
        Card("Paper shadow", parent, 3, -5, width, height, new Color(0.12f, 0.06f, 0.035f, 0.9f));
        Card("Paper rim", parent, 0, 0, width, height, Caramel);
        Card("Paper", parent, 0, 0, width - 12f, height - 12f, Cream);
        Card("Paper inset", parent, 0, 0, width - 30f, height - 30f, SoftPaper);
    }

    private void ReceiptRibbon(RectTransform parent)
    {
        Card("Receipt ribbon", parent, 0, 193, 242, 37, Sage);
        Label("Receipt masthead", parent, 0, 193, 224, 32, 19, Color.white).text = "EGG BREAKFAST";
    }

    private void Rule(RectTransform parent, float y)
    {
        for (int i = 0; i < 23; i++)
            Card("Receipt perforation", parent, (i - 11) * 29f, y, 17f, 2f, Caramel);
    }

    private void ResultStat(string objectName, string caption, float x, Color accent)
    {
        Card(caption + " border", receipt, x, -7, 208, 94, Caramel);
        Card(caption + " card", receipt, x, -7, 204, 90, Cream);
        Card(caption + " accent", receipt, x, 34, 204, 8, accent);
        TMP_Text value = RepositionText(objectName, x, 1, 193, 48, 39, Ink);
        value.fontStyle = FontStyles.Bold;
        Label(caption, receipt, x, -34, 197, 27, 17, Sage).text = caption;
    }

    private TMP_Text RepositionText(string objectName, float x, float y, float width, float height,
        float size, Color color)
    {
        var rect = (RectTransform)receipt.Find(objectName);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        rect.SetAsLastSibling();
        TMP_Text label = rect.GetComponent<TMP_Text>();
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    private void StyleResultButton(string objectName, float x, string caption, Color color)
    {
        var rect = (RectTransform)receipt.Find(objectName);
        rect.anchoredPosition = new Vector2(x, -181);
        rect.sizeDelta = new Vector2(203, 52);
        var button = rect.GetComponent<Button>();
        StyleButton(button, color);
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        label.text = caption;
        label.fontSize = 22;
        label.fontStyle = FontStyles.Bold;
        label.color = Ink;
        label.raycastTarget = false;
    }

    private void AddItem(BreakfastUpgrade upgrade, string title, string description, float y)
    {
        var parent = (RectTransform)overlay.transform;
        Card(title + " border", parent, 0, y, 704, 78, Caramel);
        Card(title + " card", parent, 0, y, 700, 74, Cream);
        ItemIcon(upgrade, parent, y);
        Label(title, parent, -84, y + 13f, 360, 33, 25, Ink, TextAlignmentOptions.Left).text = title;
        Label(title + " description", parent, -84, y - 15f, 360, 31, 18, Ink,
            TextAlignmentOptions.Left).text = description;
        Button button = ButtonAt(title + " action", parent, 232, y, 199, 48, Honey, "");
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
        receipt.gameObject.SetActive(false);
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
                : $"{BreakfastProgress.Price(upgrade)} {(bluePlate ? "COINS" : "POINTS")}";
        }
    }

    private void ItemIcon(BreakfastUpgrade upgrade, RectTransform parent, float y)
    {
        Color tile = upgrade == BreakfastUpgrade.BluePlate
            ? new Color(0.76f, 0.85f, 0.93f) : new Color(0.81f, 0.84f, 0.66f);
        Card("Item illustration tile", parent, -306, y, 62, 58, tile);
        if (upgrade == BreakfastUpgrade.BluePlate && platePreview != null)
        {
            Image preview = Card("Porcelain preview", parent, -306, y, 59, 51, Color.white);
            preview.sprite = platePreview;
            preview.preserveAspect = true;
            return;
        }

        if (upgrade == BreakfastUpgrade.OrderChecklist)
        {
            Card("Checklist paper", parent, -306, y, 33, 39, SoftPaper);
            for (int i = 0; i < 3; i++)
            {
                Card("Checklist square", parent, -315, y + 10 - i * 9, 4, 4, Sage);
                Card("Checklist line", parent, -304, y + 10 - i * 9, 13, 3, Sage);
            }
            return;
        }

        Label("Undo arrow", parent, -306, y + 1, 55, 50, 34, Sage).text = "↶";
    }

    private static Image Card(string objectName, RectTransform parent, float x, float y,
        float width, float height, Color color)
    {
        Image image = AddRect(objectName, parent, x, y, width, height).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void StyleButton(Button button, Color color)
    {
        var image = button.targetGraphic as Image;
        if (image != null)
        {
            image.sprite = null;
            image.color = color;
            var outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = Ink;
            outline.effectDistance = new Vector2(2, 2);
        }

        ColorBlock states = button.colors;
        states.normalColor = Color.white;
        states.highlightedColor = new Color(1f, 0.96f, 0.80f);
        states.pressedColor = new Color(0.85f, 0.76f, 0.61f);
        states.selectedColor = Color.white;
        states.disabledColor = new Color(0.74f, 0.73f, 0.69f);
        button.colors = states;
    }

    private Button ButtonAt(string objectName, RectTransform parent, float x, float y, float width, float height,
        Color color, string caption)
    {
        RectTransform rect = AddRect(objectName, parent, x, y, width, height);
        Image image = rect.gameObject.AddComponent<Image>();
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        StyleButton(button, color);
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
