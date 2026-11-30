
using TMPro;
using UnityEngine;

public class GameResultUI : MonoBehaviour
{
    [Header("Result Panel")]
    [SerializeField] private GameObject resultPanel;

    [SerializeField] private GameObject[] gameplayObjects = System.Array.Empty<GameObject>();

    [Header("Result Text")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalMoneyText;
    [SerializeField] private TMP_Text successfulOrdersText;

    private UpgradeShopUI shop;
    private bool awarded;

    private void Awake()
    {
        if (resultPanel != null)
        {
            shop = UpgradeShopUI.Create(resultPanel, finalScoreText.font);
            resultPanel.SetActive(false);
        }
    }

    public void ShowResult()
    {
        if (ScoreManager.Instance == null)
        {
            Debug.LogWarning("ScoreManager not found!");
            return;
        }

        ScoreManager score = ScoreManager.Instance;

        if (!awarded)
        {
            awarded = true;
            BreakfastProgress.Current.EarnRound(score.TotalMoney, score.CurrentScore);
            BreakfastProgress.Current.Save();
        }
        shop.RefreshWallet();

        finalScoreText.text = "FINAL SCORE: " + score.CurrentScore;
        finalMoneyText.text = "TOTAL MONEY: " + score.TotalMoney;
        successfulOrdersText.text = "SUCCESSFUL ORDERS: " + score.CorrectOrders;

        foreach (GameObject gameplayObject in gameplayObjects)
            gameplayObject.SetActive(false);

        resultPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        GameManager.LoadScene("Gameplay");
    }

    public void ReturnToMainMenu()
    {
        GameManager.LoadScene("MainMenu");
    }
}
