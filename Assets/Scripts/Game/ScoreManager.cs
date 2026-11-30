using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    [SerializeField] private int correctOrderPoints = 100;
    [SerializeField] private int wrongOrderPenalty = 20;

    public int CurrentScore { get; private set; }
    public int TotalMoney { get; private set; }
    public int CorrectOrders { get; private set; }
    public int WrongOrders { get; private set; }

    public event Action OnScoreChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void AddCorrectOrder(int payment)
    {
        CurrentScore += correctOrderPoints;
        TotalMoney += Mathf.Max(0, payment);
        CorrectOrders++;

        OnScoreChanged?.Invoke();
        Debug.Log("Correct Order! Score: " + CurrentScore);
    }

    private void AddWrongOrder(int payment)
    {
        CurrentScore = Mathf.Max(0, CurrentScore - wrongOrderPenalty);
        TotalMoney = Mathf.Max(0, TotalMoney + Mathf.Min(0, payment));
        WrongOrders++;

        OnScoreChanged?.Invoke();
        Debug.Log("Wrong Order! Score: " + CurrentScore);
    }

    public void DeductPoints(int points)
    {
        if (points <= 0 || CurrentScore == 0) return;

        CurrentScore = Mathf.Max(0, CurrentScore - points);
        OnScoreChanged?.Invoke();
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        TotalMoney = 0;
        CorrectOrders = 0;
        WrongOrders = 0;

        OnScoreChanged?.Invoke();
    }

    private void OnEnable()
    {
        GameEvents.OnFoodServed += HandleFoodServed;
    }

    private void OnDisable()
    {
        GameEvents.OnFoodServed -= HandleFoodServed;
    }

    private void HandleFoodServed(bool correct, RecipeData recipe, int money)
    {
        if (correct)
        {
            AddCorrectOrder(money);
        }
        else
        {
            AddWrongOrder(money);
        }
    }



    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}