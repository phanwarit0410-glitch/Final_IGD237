using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OrderManager : MonoBehaviour, IOrderReceiver
{
    [SerializeField] private List<string> foodDatabase = new();
    [SerializeField] private RecipeDatabase recipeDatabase;
    [SerializeField] private GameResultUI gameResult;
    [SerializeField] private TMP_Text orderText;
    [SerializeField, Min(1)] private int ordersPerRound = 5;
    [SerializeField, Min(1)] private float roundSeconds = 120f;

    private int attempts;
    private float remaining;
    private int displayedSeconds = -1;
    private string orderDescription;
    private bool finished;

    public RecipeData OrderedRecipe { get; private set; }
    public bool IsWaitingForFood => !finished && OrderedRecipe != null && Time.timeScale > 0f;

    private void Start()
    {
        if (recipeDatabase == null && gameResult == null) return;
        remaining = roundSeconds;
        NextOrder();
    }

    private void Update()
    {
        if (finished || OrderedRecipe == null) return;

        remaining -= Time.deltaTime;
        RefreshOrderText();
        if (remaining <= 0f)
            FinishRound();
    }

    public void OnServed(bool correct, RecipeData served, int payment)
    {
        attempts++;
        if (attempts >= ordersPerRound)
            FinishRound();
        else
            NextOrder();
    }

    private void NextOrder()
    {
        if (recipeDatabase == null || recipeDatabase.recipes.Count == 0)
        {
            Debug.LogError("Gameplay requires at least one recipe.", this);
            FinishRound();
            return;
        }

        OrderedRecipe = recipeDatabase.recipes[Random.Range(0, recipeDatabase.recipes.Count)];
        var ingredients = new List<string>();

        foreach (var item in OrderedRecipe.ingredients)
            ingredients.Add($"{item.ingredient.displayName.Trim()} x{item.amount}");

        orderDescription = $"ORDER {attempts + 1}/{ordersPerRound}: {OrderedRecipe.displayName}\n" +
            string.Join(", ", ingredients) +
            "\nFill the center plate, pick it up, then serve on the right.";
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
