using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OrderManager : MonoBehaviour, IOrderReceiver
{
    [SerializeField] private List<string> foodDatabase = new();
    [SerializeField] private RecipeDatabase recipeDatabase;
    [SerializeField] private GameResultUI gameResult;
    [SerializeField] private CustomerManager customers;
    [SerializeField] private Texture2D customerAtlas;
    [SerializeField] private TMP_Text orderText;
    [SerializeField, Min(1)] private int ordersPerRound = 5;
    [SerializeField, Min(1)] private float roundSeconds = 120f;

    private int attempts;
    private float remaining;
    private int displayedSeconds = -1;
    private string orderDescription;
    private bool finished;
    private Coroutine customerTurn;
    private CustomerUI customerView;

    private RectTransform customerStage;
    public int OrderVersion { get; private set; }
    public int OrderNumber => Mathf.Min(attempts + 1, ordersPerRound);
    public int OrdersPerRound => ordersPerRound;
    public int SecondsRemaining => Mathf.Max(0, Mathf.CeilToInt(remaining));
    public string OrderStatus { get; private set; }
    public string CustomerName { get; private set; }

    public void SetCustomerStage(RectTransform stage) => customerStage = stage;

    public RecipeData OrderedRecipe { get; private set; }
    public bool IsWaitingForFood => !finished && OrderedRecipe != null && Time.timeScale > 0f;

    private void Start()
    {
        if (recipeDatabase == null && gameResult == null) return;
        remaining = roundSeconds;
        if (customers != null)
            customerView = CustomerUI.Create(orderText, customerStage);
        QueueNextCustomer();
    }

    private void Update()
    {
        if (finished || gameResult == null) return;

        remaining -= Time.deltaTime;
        RefreshOrderText();
        if (remaining <= 0f)
            FinishRound();
    }

    public void OnServed(bool correct, RecipeData served, int payment)
    {
        if (!IsWaitingForFood) return;
        OrderedRecipe = null;
        attempts++;
        if (customerView == null)
        {
            QueueNextCustomer();
            return;
        }
        customerTurn = StartCoroutine(ReactAndLeave(correct));
    }

    private void QueueNextCustomer()
    {
        if (attempts >= ordersPerRound)
        {
            FinishRound();
            return;
        }

        CustomerData next = customers != null ? customers.GetNextCustomer() : null;
        if (next != null)
        {
            customerTurn = StartCoroutine(WelcomeCustomer(next));
            return;
        }

        if (recipeDatabase == null || recipeDatabase.recipes.Count == 0)
        {
            Debug.LogError("Gameplay requires at least one recipe.", this);
            FinishRound();
            return;
        }
        TakeOrder(recipeDatabase.recipes[Random.Range(0, recipeDatabase.recipes.Count)], null);
    }

    private IEnumerator WelcomeCustomer(CustomerData customer)
    {
        CustomerName = customer.customerName;
        OrderStatus = "COMING TO ORDER";
        SetOrderText($"ORDER {attempts + 1}/{ordersPerRound}\n{customer.customerName} is coming to the counter.");
        customerView.Show(customer, customerAtlas);
        yield return customerView.Walk(true, 0.75f);
        customerTurn = null;
        TakeOrder(customer.preferredRecipe, customer.customerName);
    }

    private IEnumerator ReactAndLeave(bool correct)
    {
        OrderStatus = correct ? "THANK YOU!" : "WRONG ORDER";
        SetOrderText(correct ? "Thanks for breakfast!" : "That was a different order.");
        yield return customerView.React(correct);
        yield return customerView.Walk(false, 0.55f);
        customerView.Hide();
        customerTurn = null;
        QueueNextCustomer();
    }

    private void TakeOrder(RecipeData recipe, string customerName)
    {
        OrderStatus = null;
        OrderVersion++;
        OrderedRecipe = recipe;
        var ingredients = new List<string>();
        foreach (var item in recipe.ingredients)
            ingredients.Add($"{item.ingredient.displayName.Trim()} x{item.amount}");
        string guest = string.IsNullOrEmpty(customerName) ? "" : $"{customerName} wants ";
        SetOrderText($"ORDER {attempts + 1}/{ordersPerRound}: {guest}{recipe.displayName}\n" +
            string.Join(", ", ingredients) + "\nPrepare in the center. Serve on the right.");
    }

    private void SetOrderText(string description)
    {
        orderDescription = description;
        displayedSeconds = -1;
        RefreshOrderText();
    }

    private void RefreshOrderText()
    {
        int seconds = Mathf.Max(0, Mathf.CeilToInt(remaining));
        if (seconds == displayedSeconds) return;

        displayedSeconds = seconds;
        orderText.text = $"{orderDescription}\nTIME: {seconds}s";
    }

    private void FinishRound()
    {
        if (finished) return;

        finished = true;
        OrderedRecipe = null;
        if (customerTurn != null)
            StopCoroutine(customerTurn);
        if (customerView != null)
            customerView.Hide();
        gameResult.ShowResult();
    }

    public Order GenerateRandomOrder()
    {
        var items = new List<OrderItem>();
        if (foodDatabase.Count > 0)
        {
            int itemCount = Random.Range(1, 4);
            for (int i = 0; i < itemCount; i++)
                items.Add(new OrderItem(foodDatabase[Random.Range(0, foodDatabase.Count)], 1));
        }

        return new Order(System.Guid.NewGuid().ToString(), items);
    }
}
