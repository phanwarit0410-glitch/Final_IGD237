using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BreakfastShopUI : MonoBehaviour
{
    [SerializeField] private Texture2D shopArt;
    [SerializeField] private OrderManager orders;
    [SerializeField] private PlayerHand hand;
    [SerializeField] private TMP_Text oldOrder;
    [SerializeField] private TMP_Text oldScore;
    [SerializeField] private TMP_Text oldMoney;
    [SerializeField] private TMP_Text oldFeedback;
    [SerializeField] private Button clearPlate;
    [SerializeField] private Button pause;
    [SerializeField] private MonoBehaviour[] foodTargets;

    private const int UndoPenalty = 5;
    private static readonly Vector2 ArtSize = new(1672f, 941f);
    private static readonly Color Ink = new(0.22f, 0.08f, 0.035f);
    private RectTransform stage;
    private GameObject letterbox;
    private RectTransform canvasRect;
    private TMP_Text score;
    private TMP_Text money;
    private TMP_Text timer;
    private TMP_Text customer;
    private TMP_Text title;
    private readonly Image[] ingredientIcons = new Image[4];
    private readonly TMP_Text[] ingredientAmounts = new TMP_Text[4];
    private readonly Image[] plateIcons = new Image[4];
    private readonly TMP_Text[] plateAmounts = new TMP_Text[4];
    private Bowl prepBowl;
    private Image heldFood;
    private Button trash;
    private Button undo;
    private TMP_Text extraFoodWarning;
    private int lastUndoOrder = -1;
    private int checklistVersion = -1;
    private RecipeData checklistRecipe;
    private RecipeData shownRecipe;

    private void Awake()
    {
        if (shopArt == null) return;

        canvasRect = (RectTransform)oldOrder.transform.parent;
        var container = new GameObject("Illustrated Breakfast Shop", typeof(RectTransform), typeof(RectMask2D), typeof(RawImage));
        stage = container.GetComponent<RectTransform>();
        letterbox = new GameObject("Shop viewport", typeof(RectTransform), typeof(Image));
        var viewport = letterbox.GetComponent<RectTransform>();
        viewport.SetParent(canvasRect, false);
        viewport.SetAsFirstSibling();
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = viewport.offsetMax = Vector2.zero;
        letterbox.GetComponent<Image>().color = Ink;
        stage.SetParent(viewport, false);
        stage.anchorMin = stage.anchorMax = new Vector2(0.5f, 0.5f);
        stage.sizeDelta = ArtSize;
        container.GetComponent<RawImage>().texture = shopArt;

        foreach (TMP_Text previous in new[] { oldOrder, oldScore, oldMoney, oldFeedback })
            previous.enabled = false;
        clearPlate.gameObject.SetActive(false);
        pause.gameObject.SetActive(false);

        score = Label("Score", 770, 35, 98, 49, 34);
        timer = Label("Time", 1052, 35, 98, 49, 34);
        money = Label("Money", 1380, 35, 80, 49, 34);
        customer = Label("Customer", 1411, 120, 335, 45, 25);
        title = Label("Recipe", 1411, 165, 365, 62, 40);
        for (int i = 0; i < ingredientIcons.Length; i++)
        {
            float y = 224 + i * 62;
            ingredientIcons[i] = Icon("Order ingredient", 1360, y, 116, 59);
            ingredientAmounts[i] = Label("Quantity", 1490, y, 104, 60, 39);
        }

        AddFoodTarget(0, 190, 670, 220, 132);
        AddFoodTarget(1, 421, 670, 220, 132);
        AddFoodTarget(2, 190, 823, 220, 136);
        AddFoodTarget(3, 421, 823, 220, 136);
        AddFoodTarget(4, 848, 718, 440, 220);
        AddFoodTarget(5, 1390, 718, 440, 220);
        Hotspot("Clear plate", 848, 886, 340, 64).onClick.AddListener(clearPlate.onClick.Invoke);
        Hotspot("Pause", 1567, 36, 180, 55).onClick.AddListener(pause.onClick.Invoke);
        AddTrashButton();
        if (BreakfastProgress.Current.Owns(BreakfastUpgrade.UndoIngredient))
            AddUndoButton();
        if (BreakfastProgress.Current.Owns(BreakfastUpgrade.OrderChecklist))
        {
            extraFoodWarning = Label("Checklist warning", 1411, 446, 330, 34, 24);
            extraFoodWarning.color = new Color(0.58f, 0.14f, 0.10f);
        }
        heldFood = Icon("Held ingredient or dish", 0, 0, 142, 142);
        prepBowl = (Bowl)foodTargets[4];
        for (int i = 0; i < plateIcons.Length; i++)
        {
            plateIcons[i] = Icon("Placed ingredient", 848, 710, 90, 90);
            plateAmounts[i] = Label("Placed quantity", 848, 710, 66, 35, 24);
            plateAmounts[i].enabled = false;
        }

        orders.SetCustomerStage(stage);
        FitStage();
        UpdateOrder();
    }

    private void LateUpdate()
    {
        if (stage == null) return;
        if (!orders.isActiveAndEnabled)
        {
            letterbox.SetActive(false);
            return;
        }

        FitStage();
        ScoreManager points = ScoreManager.Instance;
        if (points != null)
        {
            score.SetText("{0}", points.CurrentScore);
            money.SetText("{0}", points.TotalMoney);
        }
        timer.SetText("{0}s", orders.SecondsRemaining);
        UpdateOrder();
        UpdateChecklist();
        if (undo != null) undo.interactable = CanUndo();
        UpdateHeldFood();
        UpdatePlate();
        trash.interactable = hand.HeldIngredient != null && Time.timeScale > 0f;
    }

    private void FitStage()
    {
        Vector2 area = canvasRect.rect.size;
        float scale = Mathf.Min(area.x / ArtSize.x, area.y / ArtSize.y);
        stage.localScale = new Vector3(scale, scale, 1f);
    }

    private void UpdateOrder()
    {
        customer.text = $"ORDER {orders.OrderNumber}/{orders.OrdersPerRound} · {orders.CustomerName}";
        RecipeData recipe = orders.OrderedRecipe;
        title.text = recipe != null ? recipe.displayName.ToUpperInvariant() : orders.OrderStatus ?? "";
        if (shownRecipe == recipe) return;

        shownRecipe = recipe;
        for (int i = 0; i < ingredientIcons.Length; i++)
        {
            bool visible = recipe != null && i < recipe.ingredients.Count;
            ingredientIcons[i].enabled = visible;
            ingredientAmounts[i].enabled = visible;
            if (!visible) continue;

            RecipeIngredient part = recipe.ingredients[i];
            ingredientIcons[i].sprite = part.ingredient.icon;
            ingredientAmounts[i].SetText("×{0}", part.amount);
        }
    }

    private static Sprite GetPlatedArt(RecipeData recipe)
    {
        if (recipe == null) return null;
        if (BreakfastProgress.Current.BluePlateEquipped && recipe.bluePlatedIcon != null)
            return recipe.bluePlatedIcon;
        return recipe.platedIcon;
    }

    private void UpdateChecklist()
    {
        if (extraFoodWarning == null) return;
        RecipeData recipe = orders.OrderedRecipe;
        if (checklistRecipe == recipe && checklistVersion == prepBowl.ContentsVersion) return;

        checklistRecipe = recipe;
        checklistVersion = prepBowl.ContentsVersion;
        if (recipe == null)
        {
            extraFoodWarning.text = "";
            return;
        }

        for (int i = 0; i < ingredientAmounts.Length && i < recipe.ingredients.Count; i++)
        {
            RecipeIngredient item = recipe.ingredients[i];
            prepBowl.Contents.TryGetValue(item.ingredient, out int count);
            ingredientAmounts[i].text = $"×{item.amount}" + (count == item.amount ? "  OK" : "");
            ingredientAmounts[i].color = count == item.amount ? new Color(0.22f, 0.39f, 0.13f) : Ink;
        }

        extraFoodWarning.text = RecipeValidator.Validate(prepBowl.Contents, recipe).extra.Count > 0
            ? "EXTRA FOOD ON THE PLATE" : "";
    }

    private bool CanUndo() =>
        orders.IsWaitingForFood && lastUndoOrder != orders.OrderVersion &&
        prepBowl.HasPlacedIngredients && hand.HeldBowl == null;

    private void AddUndoButton()
    {
        const float x = 1390f;
        const float y = 886f;
        PaintRectangle("Undo shadow", x + 3f, y + 5f, 325, 64, Ink);
        Image background = PaintRectangle("Undo Ingredient", x, y, 325, 64, new Color(1f, 0.9f, 0.7f));
        background.raycastTarget = true;
        undo = background.gameObject.AddComponent<Button>();
        undo.targetGraphic = background;
        undo.interactable = false;
        Label("Undo label", x, y, 310, 50, 29).text = $"UNDO (-{UndoPenalty})";
        undo.onClick.AddListener(() =>
        {
            if (!CanUndo() || !prepBowl.TryUndoLastIngredient()) return;

            lastUndoOrder = orders.OrderVersion;
            ScoreManager.Instance?.DeductPoints(UndoPenalty);
        });
    }

    private void UpdatePlate()
    {
        bool carrying = hand.HeldBowl == prepBowl && heldFood.enabled;
        Vector2 center = carrying ? heldFood.rectTransform.anchoredPosition : new Vector2(848f, -718f);
        float scale = carrying ? 0.5f : 1f;
        bool showsPlatedArt = carrying && GetPlatedArt(prepBowl.CompletedRecipe) != null;
        int count = showsPlatedArt ? 0 : Mathf.Min(prepBowl.Contents.Count, plateIcons.Length);
        int index = 0;

        foreach (var item in prepBowl.Contents)
        {
            if (index == count) break;

            float x = (index - (count - 1) * 0.5f) * 89f;
            float y = index % 2 == 0 ? 10f : -10f;
            Vector2 position = center + new Vector2(x, y) * scale;
            Image icon = plateIcons[index];
            icon.rectTransform.anchoredPosition = position;
            icon.rectTransform.sizeDelta = Vector2.one * (90f * scale);
            icon.sprite = item.Key.icon;
            icon.enabled = true;

            TMP_Text amount = plateAmounts[index];
            amount.rectTransform.anchoredPosition = position + new Vector2(28f, -33f) * scale;
            amount.rectTransform.localScale = Vector3.one * scale;
            amount.enabled = item.Value > 1;
            if (amount.enabled)
                amount.SetText("×{0}", item.Value);

            index++;
        }

        for (; index < plateIcons.Length; index++)
        {
            plateIcons[index].enabled = false;
            plateAmounts[index].enabled = false;
        }
    }

    private void UpdateHeldFood()
    {
        Sprite sprite = hand.HeldIngredient != null ? hand.HeldIngredient.icon : null;
        bool carrying = hand.HeldBowl != null;
        RecipeData recipe = carrying ? hand.HeldBowl.CompletedRecipe : null;
        Sprite plated = GetPlatedArt(recipe);
        if (carrying)
            sprite = plated != null ? plated : hand.PlateIcon;

        Pointer pointer = Pointer.current;
        heldFood.enabled = sprite != null && pointer != null;
        if (!heldFood.enabled) return;

        heldFood.sprite = sprite;
        heldFood.color = carrying && plated == null && BreakfastProgress.Current.BluePlateEquipped
            ? new Color(0.59f, 0.79f, 1f) : Color.white;
        float size = plated != null ? 305f : carrying ? 220f : 142f;
        heldFood.rectTransform.sizeDelta = Vector2.one * size;
        Vector2 pointerPosition = pointer.position.ReadValue();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, pointerPosition, null, out Vector2 local))
            heldFood.rectTransform.anchoredPosition = local + new Vector2(ArtSize.x * 0.5f + 34f, -ArtSize.y * 0.5f + 28f);
    }

    private void AddFoodTarget(int index, float x, float y, float width, float height)
    {
        MonoBehaviour target = foodTargets[index];
        Hotspot(target.gameObject.name, x, y, width, height).onClick.AddListener(() =>
        {
            var data = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(target.gameObject, data, ExecuteEvents.pointerClickHandler);
        });
    }

    private void AddTrashButton()
    {
        const float x = 610f;
        const float y = 875f;
        const float width = 82f;
        const float height = 76f;
        var cream = new Color(1f, 0.9f, 0.7f);

        PaintRectangle("Trash shadow", x + 3f, y + 5f, width, height, Ink);
        Image background = PaintRectangle("Trash", x, y, width, height, cream);
        background.raycastTarget = true;
        var outline = background.gameObject.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(3f, 3f);

        trash = background.gameObject.AddComponent<Button>();
        trash.targetGraphic = background;
        ColorBlock stateColors = trash.colors;
        stateColors.highlightedColor = new Color(1f, 1f, 0.85f);
        stateColors.pressedColor = new Color(0.83f, 0.73f, 0.56f);
        stateColors.disabledColor = new Color(0.83f, 0.76f, 0.66f);
        trash.colors = stateColors;
        trash.onClick.AddListener(() =>
        {
            if (Time.timeScale > 0f && hand.HeldIngredient != null)
                hand.ClearHeld();
        });
        trash.interactable = false;

        PaintRectangle("Trash handle", x, y - 17f, 13f, 7f, Ink);
        PaintRectangle("Trash lid", x, y - 10f, 37f, 7f, Ink);
        PaintRectangle("Trash bin", x, y + 8f, 28f, 27f, Ink);
        PaintRectangle("Trash groove", x - 5f, y + 7f, 3f, 16f, cream);
        PaintRectangle("Trash groove", x + 5f, y + 7f, 3f, 16f, cream);
    }

    private Image PaintRectangle(string objectName, float x, float y, float width, float height, Color color)
    {
        Image image = Icon(objectName, x, y, width, height);
        image.color = color;
        image.enabled = true;
        return image;
    }

    private Button Hotspot(string objectName, float x, float y, float width, float height)
    {
        Image image = Icon(objectName, x, y, width, height);
        image.enabled = true;
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.clear;
        colors.highlightedColor = new Color(1f, 0.94f, 0.72f, 0.13f);
        colors.selectedColor = Color.clear;
        colors.pressedColor = new Color(0.42f, 0.23f, 0.06f, 0.19f);
        colors.disabledColor = Color.clear;
        button.colors = colors;
        image.canvasRenderer.SetColor(Color.clear);
        return button;
    }

    private TMP_Text Label(string objectName, float x, float y, float width, float height, float size)
    {
        TMP_Text label = MakeElement(objectName, typeof(TextMeshProUGUI), x, y, width, height).GetComponent<TMP_Text>();
        label.font = oldOrder.font;
        label.fontStyle = FontStyles.Bold;
        label.fontSize = size;
        label.enableAutoSizing = true;
        label.fontSizeMin = size * 0.62f;
        label.fontSizeMax = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Ink;
        label.raycastTarget = false;
        return label;
    }

    private Image Icon(string objectName, float x, float y, float width, float height)
    {
        Image icon = MakeElement(objectName, typeof(Image), x, y, width, height).GetComponent<Image>();
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        icon.enabled = false;
        return icon;
    }

    private GameObject MakeElement(string objectName, System.Type component, float x, float y, float width, float height)
    {
        var element = new GameObject(objectName, typeof(RectTransform), component);
        var rect = element.GetComponent<RectTransform>();
        rect.SetParent(stage, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
        return element;
    }
}
