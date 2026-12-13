using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreTxt;
    [SerializeField] private OrderManager orderManager;

    public int TotalScore
    {
        get
        {
            return totalScore;
        }
        set
        {
            totalScore = value;
            UpdateScore();
        }
    }

    private int totalScore;

    void Start()
    {
        orderManager.OnOrderCompleted += AddCompletedOrderScore;
    }

    private void OnDisable()
    {
        orderManager.OnOrderCompleted -= AddCompletedOrderScore;
    }

    void AddCompletedOrderScore(Order order)
    {
        int earnedScore = order.Recipe.ScorePoints;
        earnedScore += order.Drink.ScorePoints;

        TotalScore += earnedScore;
    }

    void UpdateScore()
    {
        scoreTxt.text = totalScore.ToString();
    }
}
