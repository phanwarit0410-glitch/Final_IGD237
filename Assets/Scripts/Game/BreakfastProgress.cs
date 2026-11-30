using System;
using UnityEngine;

public enum BreakfastUpgrade
{
    BluePlate,
    OrderChecklist,
    UndoIngredient
}

[Serializable]
public sealed class BreakfastProgress
{
    private const string SaveKey = "EggBreakfast.Progress.v1";
    private static BreakfastProgress current;
    public static BreakfastProgress Current => current ??= Load();

    [SerializeField] private int money;
    [SerializeField] private int points;
    [SerializeField] private int highScore;
    [SerializeField] private bool bluePlate;
    [SerializeField] private bool bluePlateEquipped;
    [SerializeField] private bool orderChecklist;
    [SerializeField] private bool undoIngredient;

    public int Money => money;
    public int Points => points;
    public int HighScore => highScore;
    public bool BluePlateEquipped => bluePlate && bluePlateEquipped;

    public static int Price(BreakfastUpgrade upgrade) => upgrade switch
    {
        BreakfastUpgrade.BluePlate => 25,
        BreakfastUpgrade.OrderChecklist => 350,
        BreakfastUpgrade.UndoIngredient => 450,
        _ => throw new ArgumentOutOfRangeException(nameof(upgrade))
    };

    public bool Owns(BreakfastUpgrade upgrade) => upgrade switch
    {
        BreakfastUpgrade.BluePlate => bluePlate,
        BreakfastUpgrade.OrderChecklist => orderChecklist,
        BreakfastUpgrade.UndoIngredient => undoIngredient,
        _ => false
    };

    public bool CanUnlock(BreakfastUpgrade upgrade) =>
        !Owns(upgrade) && (upgrade == BreakfastUpgrade.BluePlate ? money : points) >= Price(upgrade);

    public bool TryUnlock(BreakfastUpgrade upgrade)
    {
        if (!CanUnlock(upgrade)) return false;
        int price = Price(upgrade);

        switch (upgrade)
        {
            case BreakfastUpgrade.BluePlate:
                money -= price;
                bluePlate = true;
                bluePlateEquipped = true;
                break;
            case BreakfastUpgrade.OrderChecklist:
                points -= price;
                orderChecklist = true;
                break;
            case BreakfastUpgrade.UndoIngredient:
                points -= price;
                undoIngredient = true;
                break;
        }

        return true;
    }

    public void TogglePlate()
    {
        if (bluePlate)
            bluePlateEquipped = !bluePlateEquipped;
    }

    public void EarnRound(int roundMoney, int roundScore)
    {
        money = (int)Math.Min(int.MaxValue, (long)money + Mathf.Max(0, roundMoney));
        points = (int)Math.Min(int.MaxValue, (long)points + Mathf.Max(0, roundScore));
        highScore = Mathf.Max(highScore, roundScore);
    }

    public void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    private static BreakfastProgress Load()
    {
        string stored = PlayerPrefs.GetString(SaveKey);
        if (!string.IsNullOrEmpty(stored))
        {
            try
            {
                return JsonUtility.FromJson<BreakfastProgress>(stored) ?? new BreakfastProgress();
            }
            catch (ArgumentException)
            {
                Debug.LogWarning("Could not read breakfast progress. Starting a new profile.");
            }
        }

        return new BreakfastProgress();
    }
}
